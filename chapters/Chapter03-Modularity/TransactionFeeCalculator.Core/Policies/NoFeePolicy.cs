namespace TransactionFeeCalculator.Core.Policies;

public class NoFeePolicy : IFeePolicy
{
    public decimal Calculate(decimal amount)
    {
        return 0m;
    }
}