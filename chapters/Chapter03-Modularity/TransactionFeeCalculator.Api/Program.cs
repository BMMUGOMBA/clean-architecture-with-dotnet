using TransactionFeeCalculator.Core;
using TransactionFeeCalculator.Core.Policies;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
    "Transaction Fee Calculator API");

app.MapGet("/api/fees", CalculateFee);

app.Run();

static IResult CalculateFee(
    decimal amount,
    string policy = "standard")
{
    IFeePolicy? feePolicy = policy.ToLowerInvariant() switch
    {
        "standard" => new PercentageFeePolicy(0.02m),

        "premium" => new PercentageFeePolicy(0.01m),

        "fixed" => new FixedFeePolicy(5m),

        "free" => new NoFeePolicy(),

        "tiered" => new TieredFeePolicy(),

        _ => null
    };

    if (feePolicy is null)
    {
        return Results.BadRequest(new
        {
            message = "Invalid fee policy."
        });
    }

    try
    {
        FeeCalculator calculator = new(feePolicy);

        decimal fee = calculator.CalculateFee(amount);

        return Results.Ok(new
        {
            amount,
            policy,
            fee,
            total = amount + fee
        });
    }
    catch (ArgumentOutOfRangeException)
    {
        return Results.BadRequest(new
        {
            message =
                "Transaction amount must be greater than zero."
        });
    }
}