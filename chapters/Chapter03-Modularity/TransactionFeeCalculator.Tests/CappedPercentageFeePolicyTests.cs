using TransactionFeeCalculator.Core;
using TransactionFeeCalculator.Core.Policies;
using Xunit;

namespace TransactionFeeCalculator.Tests;

public class CappedPercentageFeePolicyTests
{
    [Theory]
    [InlineData(50, 1)]
    [InlineData(100, 2)]
    [InlineData(250, 5)]
    [InlineData(500, 5)]
    [InlineData(1000, 5)]
    public void Calculate_ReturnsCorrectCappedFee(
        decimal amount,
        decimal expectedFee)
    {
        // Arrange
        var policy =
            new CappedPercentageFeePolicy(0.02m, 5m);

        var calculator = new FeeCalculator(policy);

        // Act
        decimal actualFee = calculator.CalculateFee(amount);

        // Assert
        Assert.Equal(expectedFee, actualFee);
    }

    [Fact]
    public void Constructor_NegativeMaximumFee_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CappedPercentageFeePolicy(0.02m, -5m));
    }

    [Fact]
    public void Constructor_InvalidRate_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CappedPercentageFeePolicy(1.5m, 5m));
    }

    [Fact]
    public void Calculate_ZeroMaximumFee_ReturnsZero()
    {
        var policy =
            new CappedPercentageFeePolicy(0.02m, 0m);

        var calculator = new FeeCalculator(policy);

        decimal result = calculator.CalculateFee(1000m);

        Assert.Equal(0m, result);
    }
}