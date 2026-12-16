using TransactionFeeCalculator.Core;
using Xunit;

namespace TransactionFeeCalculator.Tests;

public class FeeCalculatorTests
{
    [Fact]
    public void Calculate_WithValidAmount_ReturnsExpectedFee()
    {
        //Arrange
        FeeCalculator calculator = new();

        //Act 
        decimal result = calculator.CalculateFee(1000m);

        //Assert
        Assert.Equal(20m, result);
    }

    [Theory]
[InlineData(100, 2)]
[InlineData(250, 5)]
[InlineData(500, 10)]
[InlineData(1000, 20)]
[InlineData(5000, 100)]
public void CalculateFee_WithDifferentAmounts_ReturnsExpectedFee(
    int amount,
    int expectedFee)
{
    // Arrange
    FeeCalculator calculator = new();

    // Act
    decimal result = calculator.CalculateFee(amount);

    // Assert
    Assert.Equal((decimal)expectedFee, result);
}

public static TheoryData<decimal, decimal> RoundingCases =>
    new()
    {
        { 10.25m, 0.21m },
        { 10.75m, 0.22m },
        { 10.24m, 0.20m },
        { 0.01m, 0.00m },
        { 0.25m, 0.01m },
        { 99.99m, 2.00m }
    };

    [Theory]
[MemberData(nameof(RoundingCases))]
public void CalculateFee_WithFractionalAmounts_AppliesCorrectRounding(
    decimal amount,
    decimal expectedFee)
{
    // Arrange
    FeeCalculator calculator = new();

    // Act
    decimal result = calculator.CalculateFee(amount);

    // Assert
    Assert.Equal(expectedFee, result);
}

[Theory]
[InlineData(0)]
[InlineData(-1)]
[InlineData(-100)]
[InlineData(-1000)]
public void CalculateFee_WithNonPositiveAmount_ThrowsException(
    int amount)
{
    // Arrange
    FeeCalculator calculator = new();

    // Act and Assert
    Assert.Throws<ArgumentOutOfRangeException>(
        () => calculator.CalculateFee(amount)
    );
}

[Fact]
public void CalculateFee_WithZeroAmount_IdentifiesInvalidParameter()
{
    // Arrange
    FeeCalculator calculator = new();

    // Act
    ArgumentOutOfRangeException exception =
        Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.CalculateFee(0m)
        );

    // Assert
    Assert.Equal("amount", exception.ParamName);
}
}