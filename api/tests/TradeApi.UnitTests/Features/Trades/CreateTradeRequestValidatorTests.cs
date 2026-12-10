using FluentValidation.Results;
using TradeApi.Application.Features.Trades.CreateTrade;
using TradeApi.Domain;

namespace TradeApi.UnitTests.Features.Trades;

public class CreateTradeRequestValidatorTests
{
    private readonly CreateTradeRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_IsValid()
    {
        Assert.True(_validator.Validate(new CreateTradeRequest("EURUSD", TradeSide.Buy, 1500m, 1.0825m)).IsValid);
    }

    [Fact]
    public void Validate_AllFieldsMissing_ReportsRequiredForEach()
    {
        var result = _validator.Validate(new CreateTradeRequest(null, null, null, null));

        Assert.Equal(["Price", "Quantity", "Side", "Symbol"], InvalidFields(result));
        Assert.All(result.Errors, error => Assert.EndsWith("is required.", error.ErrorMessage));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_BlankSymbol_ReportsSymbolOnce(string symbol)
    {
        var result = _validator.Validate(new CreateTradeRequest(symbol, TradeSide.Buy, 1m, 1m));

        Assert.Equal("Symbol", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void Validate_UndefinedSide_ReportsSideOnce()
    {
        var result = _validator.Validate(new CreateTradeRequest("EURUSD", (TradeSide)42, 1m, 1m));

        Assert.Equal("Side", Assert.Single(result.Errors).PropertyName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.0001)]
    [InlineData(-100)]
    public void Validate_NonPositiveQuantityAndPrice_ReportsBoth(decimal value)
    {
        var result = _validator.Validate(new CreateTradeRequest("EURUSD", TradeSide.Buy, value, value));

        Assert.Equal(["Price", "Quantity"], InvalidFields(result));
    }

    private static IEnumerable<string> InvalidFields(ValidationResult result) =>
        result.Errors.Select(error => error.PropertyName).Order();
}
