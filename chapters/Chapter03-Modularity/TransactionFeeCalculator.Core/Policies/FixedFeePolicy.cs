namespace TransactionFeeCalculator.Core.Policies;

public class FixedFeePolicy : IFeePolicy
{
    private readonly decimal _fixedFee;

    public FixedFeePolicy(decimal fixedFee)
    {
        if(fixedFee < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fixedFee),
                "Fixed fee cannot be negative."
            );
        }

        _fixedFee = fixedFee;
    }

    public decimal Calculate(decimal amount)
    {
        return _fixedFee;
    }
}