namespace TradeApi.Domain;

/// <summary>Lifecycle state of a trade.</summary>
public enum TradeStatus
{
    /// <summary>The trade is active and can be closed.</summary>
    Open,

    /// <summary>The trade has been closed.</summary>
    Closed,
}
