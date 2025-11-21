using Xunit;
using Fintranet.Rules;
using FluentAssertions;
using Fintranet.Domain;
using Fintranet.Services;

namespace Finteranet.Unit.Tests;

public class CongestionTaxCalculatorTests
{
    private readonly CongestionTaxCalculator _calculator;

    public CongestionTaxCalculatorTests()
    {
        ITollRuleRepository repo = new InMemoryTollRuleRepository();
        _calculator = new CongestionTaxCalculator(repo);
    }

    [Fact]
    public void FreeVehicle_ShouldReturnZero()
    {
        // Arrange
        IVehicle moto = new Motorbike();
        var passes = new List<DateTime>
        {
            DateTime.Parse("2013-02-08 07:30")
        };

        // Act
        var tax = _calculator.GetTax(moto, passes);

        // Assert
        tax.Should().Be(0);
    }

    [Fact]
    public void FreeDate_Saturday_ShouldReturnZero()
    {
        // Arrange
        IVehicle car = new Car();
        var passes = new List<DateTime>
        {
            DateTime.Parse("2013-02-09 08:00") // Saturday
        };

        // Act
        var tax = _calculator.GetTax(car, passes);

        // Assert
        tax.Should().Be(0);
    }

    [Fact]
    public void SinglePass_ShouldReturnCorrectFee()
    {
        // Arrange
        IVehicle car = new Car();
        var passes = new List<DateTime>
        {
            DateTime.Parse("2013-02-08 06:20") // Fee 8
        };

        // Act
        var tax = _calculator.GetTax(car, passes);

        // Assert
        tax.Should().Be(8);
    }

    [Fact]
    public void MultiplePassesWithin60Minutes_ShouldChargeMaxFee()
    {
        // Arrange
        IVehicle car = new Car();
        var passes = new List<DateTime>
        {
            DateTime.Parse("2013-02-08 06:20"), // 8
            DateTime.Parse("2013-02-08 06:45"), // 13 → More than
            DateTime.Parse("2013-02-08 06:55"), // 13 same
        };

        // Act
        var tax = _calculator.GetTax(car, passes);

        // Assert
        tax.Should().Be(13);
    }

    [Fact]
    public void MultipleIntervals_ShouldCalculateEachIntervalMax()
    {
        // Arrange
        IVehicle car = new Car();
        var passes = new List<DateTime>
        {
            DateTime.Parse("2013-02-08 06:20"), // 8
            DateTime.Parse("2013-02-08 06:45"), // 13 (interval1 = 13)

            DateTime.Parse("2013-02-08 08:10"), // 13 → interval2 = 13
        };

        // Act
        var tax = _calculator.GetTax(car, passes);

        // Assert
        tax.Should().Be(26);
    }

    [Fact]
    public void Tax_ShouldBeCappedAt60_WhenDailyTotalExceedsLimit()
    {
        // Arrange
        var car = new Car();
        var passes = new List<DateTime>
        {
            DateTime.Parse("2013-02-08 06:40"), // 13
            DateTime.Parse("2013-02-08 07:10"), // 18
            DateTime.Parse("2013-02-08 08:40"), // 8
            DateTime.Parse("2013-02-08 15:40"), // 18
            DateTime.Parse("2013-02-08 16:50"), // 18 (same interval)
            DateTime.Parse("2013-02-08 17:20"), // 13
        };

        // Act
        var tax = _calculator.GetTax(car, passes);

        // Assert
        tax.Should().Be(60);
    }

    [Fact]
    public void NoPasses_ShouldReturnZero()
    {
        // Arrange
        IVehicle car = new Car();
        var passes = new List<DateTime>();

        // Act
        var tax = _calculator.GetTax(car, passes);

        // Assert
        tax.Should().Be(0);
    }
}
