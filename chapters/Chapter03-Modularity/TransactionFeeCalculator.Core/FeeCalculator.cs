using TransactionFeeCalculator.Core.Policies;

namespace TransactionFeeCalculator.Core;

public class FeeCalculator
{
    private readonly IFeePolicy _feePolicy;
    public FeeCalculator()
        : this(new PercentageFeePolicy(0.02m))
    {
        
    }

     public FeeCalculator(IFeePolicy feePolicy)
    {
        _feePolicy = feePolicy
            ?? throw new ArgumentNullException(
                nameof(feePolicy)
            );
    }

    public decimal CalculateFee(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Transaction amount must be greater than zero."
            );
        }

        decimal fee = _feePolicy.Calculate(amount);

        return Math.Round(
            fee,
            2,
            MidpointRounding.AwayFromZero
        );
    }
}