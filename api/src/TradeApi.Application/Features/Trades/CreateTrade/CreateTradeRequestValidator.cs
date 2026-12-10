using FluentValidation;

namespace TradeApi.Application.Features.Trades.CreateTrade;

/// <summary>Validation rules for <see cref="CreateTradeRequest"/>. Each field reports at most one error.</summary>
public sealed class CreateTradeRequestValidator : AbstractValidator<CreateTradeRequest>
{
    /// <summary>Defines the rules.</summary>
    public CreateTradeRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(request => request.Symbol)
            .NotEmpty().WithMessage("Symbol is required.");

        RuleFor(request => request.Side)
            .NotNull().WithMessage("Side is required.")
            .IsInEnum().WithMessage("Side must be Buy or Sell.");

        RuleFor(request => request.Quantity)
            .NotNull().WithMessage("Quantity is required.")
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

        RuleFor(request => request.Price)
            .NotNull().WithMessage("Price is required.")
            .GreaterThan(0).WithMessage("Price must be greater than 0.");
    }
}
