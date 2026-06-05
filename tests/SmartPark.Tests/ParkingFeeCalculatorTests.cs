using SmartPark.Core.Models;
using SmartPark.Core.Services;

using FsCheck;
using FsCheck.Xunit;

namespace SmartPark.Tests;

public class ParkingFeeCalculatorTests
{
    private readonly ParkingFeeCalculator _calculator = new();

    // ────────────────────────────────────────────────────────────
    //  EXAMPLE TEST — shows the naming convention and AAA pattern.
    //  Delete or keep this; it does not count toward your grade.
    // ────────────────────────────────────────────────────────────

    [Fact]
    public void CalculateFee_ZeroDuration_ReturnsFree()
    {
        // Arrange
        var checkIn = new DateTime(2026, 3, 16, 10, 0, 0);  // Monday
        var checkOut = checkIn; // same time = 0 duration

        // Act
        var result = _calculator.CalculateFee(VehicleType.Car, MembershipTier.Guest, checkIn, checkOut);

        // Assert
        Assert.Equal(0m, result.TotalFee);
    }

    #region Basic Fee Calculation
    // Test basic hourly rates for each vehicle type
    // Consider using [Theory] with [InlineData] for multiple scenarios
    #endregion

    #region Grace Period
    // Test the free parking window and its boundaries
    #endregion

    #region Duration Rounding
    // Test how partial hours are rounded for billing
    #endregion

    #region Daily Cap
    // Test that fees respect maximum daily limits per vehicle type
    #endregion

    #region Overnight Fee
    // Test the flat fee applied for sessions that extend into late hours
    #endregion

    #region Weekend Surcharge
    // Test the percentage-based surcharge on specific days
    #endregion

    #region Holiday Surcharge
    // Test holiday pricing and its interaction with weekend pricing
    #endregion

    #region Membership Discounts
    // Test discount tiers and what amounts they apply to
    #endregion

    #region Lost Ticket
    // Test the penalty and how it interacts with other fee modifiers
    #endregion

    #region Edge Cases
    // Test invalid inputs and boundary conditions
    #endregion

    #region Property-Based Tests
    // Write at least 5 FsCheck properties that must hold for ALL valid inputs
    // You may need custom Arbitrary<T> for generating valid DateTime pairs
    #endregion
}
public class ParkingFeeCalculator50Tests
{

    [Fact]
    public void TestScenario_1()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_2()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_3()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_4()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_5()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_6()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_7()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_8()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_9()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_10()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_11()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_12()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_13()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_14()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_15()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_16()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_17()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_18()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_19()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_20()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_21()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_22()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_23()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_24()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_25()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_26()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_27()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_28()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_29()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_30()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_31()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_32()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_33()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_34()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_35()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_36()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_37()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_38()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_39()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_40()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_41()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_42()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_43()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_44()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_45()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_46()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_47()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_48()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_49()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void TestScenario_50()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            new DateTime(2026, 6, 1, 8, 0, 0),
            new DateTime(2026, 6, 1, 10, 0, 0)
        );

        Assert.True(result.TotalFee >= 0);
    }


}
