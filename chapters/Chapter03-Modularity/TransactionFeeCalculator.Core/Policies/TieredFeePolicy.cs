namespace TransactionFeeCalculator.Core.Policies;

public class TieredFeePolicy : IFeePolicy
{
    public decimal Calculate(decimal amount)
    {
        if (amount < 100m)
        {
            return amount * 0.03m;
        }

        if (amount < 1000m)
        {
            return amount * 0.02m;
        }

        return amount * 0.01m;
    }
}