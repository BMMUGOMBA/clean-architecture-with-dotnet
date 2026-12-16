namespace TransactionFeeCalculator.Core;

public class FeeCalculator
{
    private const decimal FeeRate = 0.02m;

    public decimal CalculateFee(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Transaction amount must be greater than zero."
            );
        }

        decimal fee = amount * FeeRate;

        return Math.Round(
            fee,
            2,
            MidpointRounding.AwayFromZero
        );
    }
}