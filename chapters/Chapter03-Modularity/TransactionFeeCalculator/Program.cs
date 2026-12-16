using TransactionFeeCalculator.Core;

FeeCalculator calculator = new();

Console.WriteLine("Transaction Fee Calculator");

Console.Write("Enter transaction amount: ");
string ? input = Console.ReadLine();

if(!decimal.TryParse(input, out decimal amount))
{
    Console.WriteLine("Invalid Transaction Amount. ");
    return;
}

try
{
    decimal fee = calculator.CalculateFee(amount);

    Console.WriteLine($"Transaction amount: {amount:F2}");
    Console.WriteLine($"Transaction fee: {fee:F2}");
    Console.WriteLine($"Total amount: {amount + fee :F2}");
}
catch(ArgumentOutOfRangeException exception )
{
    Console.WriteLine(exception.Message);
}