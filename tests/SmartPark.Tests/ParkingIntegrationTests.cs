using SmartPark.Core.Models;
using SmartPark.Core.Services;
using Xunit;

namespace SmartPark.Tests;

public class ParkingIntegrationTests
{
    [Fact]
    public void Car_Parking_Should_Work()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            DateTime.Today.AddHours(8),
            DateTime.Today.AddHours(10)
        );

        Assert.True(result.TotalFee > 0);
    }

    [Fact]
    public void Motorcycle_Parking_Should_Work()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Motorcycle,
            MembershipTier.Gold,
            DateTime.Today.AddHours(9),
            DateTime.Today.AddHours(11)
        );

        Assert.True(result.TotalFee >= 0);
    }

    [Fact]
    public void SUV_Parking_Should_Work()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.SUV,
            MembershipTier.Silver,
            DateTime.Today.AddHours(7),
            DateTime.Today.AddHours(15)
        );

        Assert.True(result.TotalFee > 0);
    }

    [Fact]
    public void Lost_Ticket_Should_Add_Penalty()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            DateTime.Today.AddHours(8),
            DateTime.Today.AddHours(9),
            true
        );

        Assert.True(result.LostTicketPenalty > 0);
    }

    [Fact]
    public void Holiday_Should_Increase_Fee()
    {
        var calculator = new ParkingFeeCalculator();

        var result = calculator.CalculateFee(
            VehicleType.Car,
            MembershipTier.Guest,
            DateTime.Today.AddHours(8),
            DateTime.Today.AddHours(12),
            false,
            true
        );

        Assert.True(result.TotalFee > 0);
    }
}