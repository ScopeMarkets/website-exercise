using FluentValidation;
using TradeApi.Application.Abstractions;
using TradeApi.Application.Features.Trades.CloseTrade;
using TradeApi.Application.Features.Trades.CreateTrade;
using TradeApi.Application.Features.Trades.GetTrade;
using TradeApi.Application.Features.Trades.ListTrades;
using TradeApi.Infrastructure.Persistence;

namespace TradeApi.Composition;

/// <summary>Composition root: maps interfaces to implementations.</summary>
public static class ServiceRegistration
{
    /// <summary>Registers use-case handlers.</summary>
    /// <param name="services">Service collection of the host.</param>
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IListTradesHandler, ListTradesHandler>();
        services.AddScoped<IGetTradeHandler, GetTradeHandler>();
        // FluentValidation validators are stateless and thread-safe.
        services.AddSingleton<IValidator<CreateTradeRequest>, CreateTradeRequestValidator>();
        services.AddScoped<ICreateTradeHandler, CreateTradeHandler>();
        services.AddScoped<ICloseTradeHandler, CloseTradeHandler>();
        services.AddSingleton(TimeProvider.System);
    }

    /// <summary>Registers storage, seeded with sample trades.</summary>
    /// <param name="services">Service collection of the host.</param>
    public static void AddInfrastructure(this IServiceCollection services) =>
        // Singleton: holds the only copy of the data.
        services.AddSingleton<ITradeStore>(_ => new InMemoryTradeStore(SeedData.Create()));
}
