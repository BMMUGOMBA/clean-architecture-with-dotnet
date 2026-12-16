using TransactionFeeCalculator.Core;
using TransactionFeeCalculator.Core.Policies;

Console.WriteLine("Transaction Fee Calculator");

Console.WriteLine("1. Standard fee (2%)");
Console.WriteLine("2. Premium fee (1%)");
Console.WriteLine("3. Fixed fee ($5)");
Console.WriteLine("4. No fee");
Console.WriteLine("5. Tiered fee");

Console.Write("Select fee policy: ");

string? choice = Console.ReadLine();

IFeePolicy? policy = choice switch
{
    "1" => new PercentageFeePolicy(0.02m),
    "2" => new PercentageFeePolicy(0.01m),
    "3" => new FixedFeePolicy(5m),
    "4" => new NoFeePolicy(),
    "5" => new TieredFeePolicy(),
    _ => null
};

if (policy is null)
{
    Console.WriteLine("Invalid fee policy.");
    return;
}

FeeCalculator calculator = new(policy);

Console.Write("Enter transaction amount: ");

string? input = Console.ReadLine();

if (!decimal.TryParse(input, out decimal amount))
{
    Console.WriteLine("Invalid transaction amount.");
    return;
}

try
{
    decimal fee = calculator.CalculateFee(amount);

    decimal total = amount + fee;

    Console.WriteLine($"Transaction amount: {amount:F2}");
    Console.WriteLine($"Transaction fee: {fee:F2}");
    Console.WriteLine($"Total amount: {total:F2}");
}
catch (ArgumentOutOfRangeException exception)
{
    Console.WriteLine(exception.Message);
}