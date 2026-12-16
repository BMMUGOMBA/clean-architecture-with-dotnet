namespace TransactionFeeCalculator.Core.Policies;

public class PercentageFeePolicy : IFeePolicy
{
    private readonly decimal _rate;

    public PercentageFeePolicy(decimal rate)
    {
        if(rate < 0 || rate > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rate),
                "Fee must be between zero and one"
            );
        }

        _rate = rate;
    }

    public decimal Calculate(decimal amount)
    {
        return amount * _rate;
    }
}