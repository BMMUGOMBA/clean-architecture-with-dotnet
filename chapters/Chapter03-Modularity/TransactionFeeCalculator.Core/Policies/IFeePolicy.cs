namespace TransactionFeeCalculator.Core.Policies;

public interface IFeePolicy
{
    decimal Calculate(decimal amount);
}