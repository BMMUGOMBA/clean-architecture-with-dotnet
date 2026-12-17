using System.Security.Cryptography.X509Certificates;

namespace TransactionFeeCalculator.Core.Policies;

public sealed class CappedPercentageFeePolicy : IFeePolicy
{
    private readonly PercentageFeePolicy _percentagePolicy;

    private readonly decimal _maximumFee;

    public CappedPercentageFeePolicy(
        decimal rate,
        decimal maximumFee)
    {
        if(maximumFee < 0)
        {
            throw new ArgumentOutOfRangeException( 
                nameof(maximumFee)
            );
        }

        _percentagePolicy = new PercentageFeePolicy(rate);

        _maximumFee = maximumFee;
    }
        public decimal Calculate(decimal amount)
        {
            decimal calculatedFee = _percentagePolicy.Calculate(amount);

            return Math.Min(calculatedFee, _maximumFee);
        }
    
}