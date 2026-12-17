namespace TradeApi.Tests;

public class TradeStoreTests
{
    [Fact]
    public void GetAll_returns_every_trade()
    {
        var first = NewTrade();
        var second = NewTrade();
        var store = new TradeStore([first, second]);

        Assert.Equal([first, second], store.GetAll());
    }

    [Fact]
    public void Find_returns_the_trade_with_the_given_id()
    {
        var trade = NewTrade();
        var store = new TradeStore([NewTrade(), trade]);

        Assert.Equal(trade, store.Find(trade.Id));
    }

    [Fact]
    public void Find_returns_null_for_an_unknown_id()
    {
        var store = new TradeStore([NewTrade()]);

        Assert.Null(store.Find(Guid.NewGuid()));
    }

    [Fact]
    public void Added_trade_is_stored()
    {
        var store = new TradeStore([]);
        var trade = NewTrade();

        store.Add(trade);

        Assert.Equal([trade], store.GetAll());
    }

    [Fact]
    public void GetAll_returns_a_copy_that_later_changes_do_not_affect()
    {
        var trade = NewTrade();
        var store = new TradeStore([trade]);
        var before = store.GetAll();

        store.Add(NewTrade());
        store.Close(trade.Id);

        Assert.Equal([trade], before);
    }

    [Fact]
    public void Close_changes_only_the_status_of_that_trade()
    {
        var trade = NewTrade();
        var other = NewTrade();
        var store = new TradeStore([trade, other]);

        Assert.Equal(CloseResult.Closed, store.Close(trade.Id));

        Assert.Equal(trade with { Status = TradeStatus.Closed }, store.Find(trade.Id));
        Assert.Equal(other, store.Find(other.Id));
    }

    [Fact]
    public void Close_rejects_a_closed_trade()
    {
        var trade = NewTrade(TradeStatus.Closed);
        var store = new TradeStore([trade]);

        Assert.Equal(CloseResult.AlreadyClosed, store.Close(trade.Id));
    }

    [Fact]
    public void Close_reports_an_unknown_id()
    {
        var store = new TradeStore([NewTrade()]);

        Assert.Equal(CloseResult.NotFound, store.Close(Guid.NewGuid()));
    }

    // Every thread tries to close every trade in the same order, so they keep hitting the same
    // trade at the same moment. Without the lock some trades are closed more than once.
    [Fact]
    public async Task Each_trade_is_closed_only_once_when_threads_compete()
    {
        var trades = Enumerable.Range(0, 20_000).Select(_ => NewTrade()).ToArray();
        var store = new TradeStore(trades);
        var closed = 0;

        await RunOnThreads(4, () =>
        {
            foreach (var trade in trades)
            {
                if (store.Close(trade.Id) == CloseResult.Closed) Interlocked.Increment(ref closed);
            }
        });

        Assert.Equal(trades.Length, closed);
    }

    [Fact]
    public async Task No_trade_is_lost_when_threads_add_at_the_same_time()
    {
        const int threads = 4, tradesPerThread = 5_000;
        var store = new TradeStore([]);

        await RunOnThreads(threads, () =>
        {
            for (var i = 0; i < tradesPerThread; i++) store.Add(NewTrade());
        });

        Assert.Equal(threads * tradesPerThread, store.GetAll().Count);
    }

    [Fact]
    public async Task Trades_can_be_listed_while_others_are_added()
    {
        var store = new TradeStore([]);

        await ReadWhileTradesAreAdded(store, adds: 10_000, reads: 2_000, () => store.GetAll());
    }

    [Fact]
    public async Task Existing_trade_is_always_found_while_others_are_added()
    {
        var trade = NewTrade();
        var store = new TradeStore([trade]);

        await ReadWhileTradesAreAdded(store, adds: 100_000, reads: 1_000_000,
            () => { if (store.Find(trade.Id) is null) Assert.Fail("An existing trade was not found."); });
    }

    private static Trade NewTrade(TradeStatus status = TradeStatus.Open) =>
        new(Guid.NewGuid(), "EURUSD", TradeSide.Buy, 1000m, 1.05m, status, DateTimeOffset.UtcNow);

    /// <summary>
    /// Adds trades on one thread and reads on another. Both do a fixed amount of work: a reader that
    /// runs until the writer is done can keep taking the lock first and hold the writer back for a long time.
    /// </summary>
    private static async Task ReadWhileTradesAreAdded(TradeStore store, int adds, int reads, Action read)
    {
        var trades = Enumerable.Range(0, adds).Select(_ => NewTrade()).ToArray();
        using var start = new Barrier(2);
        await Task.WhenAll(
            OnThread(() =>
            {
                start.SignalAndWait();
                foreach (var trade in trades) store.Add(trade);
            }),
            OnThread(() =>
            {
                start.SignalAndWait();
                for (var i = 0; i < reads; i++) read();
            }));
    }

    /// <summary>Runs the action on dedicated threads that all start at the same moment.</summary>
    private static Task RunOnThreads(int count, Action action)
    {
        var start = new Barrier(count);
        return Task.WhenAll(Enumerable.Range(0, count).Select(_ => OnThread(() =>
        {
            start.SignalAndWait();
            action();
        })));
    }

    private static Task OnThread(Action action) =>
        Task.Factory.StartNew(action, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
}
