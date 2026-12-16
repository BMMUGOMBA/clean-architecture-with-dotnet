using TransactionFeeCalculator.Core;
using TransactionFeeCalculator.Core.Policies;
using Xunit;

namespace TransactionFeeCalculator.Tests;

public class FeePolicyTests
{
    [Fact]
    public void PercentagePolicy_WithPremiumRate_ReturnsExpectedFee()
    {
        IFeePolicy policy = new PercentageFeePolicy(0.01m);

        FeeCalculator calculator = new(policy);

        decimal result = calculator.CalculateFee(1000m);

        Assert.Equal(10m, result);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(100)]
    [InlineData(1000)]
    public void FixedPolicy_WithDifferentAmounts_ReturnsFixedFee(
        int amount)
    {
        IFeePolicy policy = new FixedFeePolicy(5m);

        FeeCalculator calculator = new(policy);

        decimal result = calculator.CalculateFee(amount);

        Assert.Equal(5m, result);
    }

    [Fact]
    public void NoFeePolicy_WithValidAmount_ReturnsZero()
    {
        IFeePolicy policy = new NoFeePolicy();

        FeeCalculator calculator = new(policy);

        decimal result = calculator.CalculateFee(1000m);

        Assert.Equal(0m, result);
    }

    public static TheoryData<decimal, decimal> TieredCases =>
        new()
        {
            { 50m, 1.50m },
            { 99.99m, 3.00m },
            { 100m, 2.00m },
            { 500m, 10.00m },
            { 999.99m, 20.00m },
            { 1000m, 10.00m },
            { 5000m, 50.00m }
        };

    [Theory]
    [MemberData(nameof(TieredCases))]
    public void TieredPolicy_WithDifferentAmounts_AppliesCorrectRate(
        decimal amount,
        decimal expectedFee)
    {
        IFeePolicy policy = new TieredFeePolicy();

        FeeCalculator calculator = new(policy);

        decimal result = calculator.CalculateFee(amount);

        Assert.Equal(expectedFee, result);
    }

    [Fact]
    public void FixedPolicy_WithNegativeFee_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FixedFeePolicy(-5m)
        );
    }

    [Fact]
    public void PercentagePolicy_WithNegativeRate_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new PercentageFeePolicy(-0.01m)
        );
    }

    [Fact]
    public void PercentagePolicy_WithRateAboveOne_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new PercentageFeePolicy(1.01m)
        );
    }

    [Fact]
    public void FeeCalculator_WithNullPolicy_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new FeeCalculator(null!)
        );
    }
}