using TransactionFeeCalculator.Core;
using TransactionFeeCalculator.Core.Policies;
using Xunit;

namespace TransactionFeeCalculator.Tests;

public class FeeCalculatorTestabilityTests
{
    private sealed class TestFeePolicy : IFeePolicy
    {
        private readonly decimal _fee;

        public decimal ReceivedAmount { get; private set; }

        public int CallCount { get; private set; }

        public TestFeePolicy(decimal fee)
        {
            _fee = fee;
        }

        public decimal Calculate(decimal amount)
        {
            ReceivedAmount = amount;

            CallCount++;

            return _fee;
        }
    }

    [Fact]
    public void CalculateFee_DelegatesToInjectedPolicy()
    {
        // Arrange
        var policy = new TestFeePolicy(7m);

        var calculator = new FeeCalculator(policy);

        // Act
        decimal result = calculator.CalculateFee(200m);

        // Assert
        Assert.Equal(7m, result);

        Assert.Equal(200m, policy.ReceivedAmount);

        Assert.Equal(1, policy.CallCount);
    }

    [Fact]
    public void CalculateFee_RoundsPolicyResult()
    {
        // Arrange
        var policy = new TestFeePolicy(1.235m);

        var calculator = new FeeCalculator(policy);

        // Act
        decimal result = calculator.CalculateFee(100m);

        // Assert
        Assert.Equal(1.24m, result);
    }

    [Fact]
    public void CalculateFee_InvalidAmount_DoesNotCallPolicy()
    {
        // Arrange
        var policy = new TestFeePolicy(7m);

        var calculator = new FeeCalculator(policy);

        // Act and Assert
        Assert.ThrowsAny<ArgumentException>(() =>
            calculator.CalculateFee(-100m));

        Assert.Equal(0, policy.CallCount);
    }
}