namespace TradeApi;

public enum TradeSide { Buy, Sell }
public enum TradeStatus { Open, Closed }

/// <summary>The outcome of <see cref="TradeStore.Close"/>.</summary>
public enum CloseResult { Closed, AlreadyClosed, NotFound }
