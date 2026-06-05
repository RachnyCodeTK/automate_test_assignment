using SmartPark.Core.Models;

namespace SmartPark.Core.Services;

/// <summary>
/// Core pricing engine.
/// </summary>
public class ParkingFeeCalculator
{
    // Hourly rates (KHR)
    private const decimal MotorcycleRatePerHour = 500m;
    private const decimal CarRatePerHour = 1000m;
    private const decimal SuvRatePerHour = 1500m;

    // Daily caps (KHR)
    private const decimal MotorcycleDailyCap = 4000m;
    private const decimal CarDailyCap = 8000m;
    private const decimal SuvDailyCap = 12000m;

    // Time rules
    private const int GracePeriodMinutes = 30;
    private const decimal OvernightFlatFee = 2000m;
    private const int OvernightHourThreshold = 22;

    // Surcharges
    private const decimal WeekendSurchargeRate = 0.20m;
    private const decimal HolidaySurchargeRate = 0.50m;

    // Membership discounts
    private const decimal SilverDiscountRate = 0.10m;
    private const decimal GoldDiscountRate = 0.25m;
    private const decimal PlatinumDiscountRate = 0.40m;

    // Penalty
    private const decimal LostTicketPenaltyAmount = 20000m;

    public ParkingFeeResult CalculateFee(
        VehicleType vehicleType,
        MembershipTier membership,
        DateTime checkIn,
        DateTime checkOut,
        bool isLostTicket = false,
        bool isHoliday = false)
    {
        if (checkOut < checkIn)
            throw new ArgumentException(
                "Check-out time cannot be before check-in time.");

        var totalMinutes = (checkOut - checkIn).TotalMinutes;

        decimal baseFee = 0m;
        decimal surcharge = 0m;
        decimal discount = 0m;
        decimal overnightFee = 0m;
        decimal lostTicketPenalty =
            isLostTicket ? LostTicketPenaltyAmount : 0m;

        if (totalMinutes > GracePeriodMinutes)
        {
            var billableMinutes = totalMinutes - GracePeriodMinutes;
            var billableHours =
                (int)Math.Ceiling(billableMinutes / 60.0);

            if (billableHours < 1)
                billableHours = 1;

            decimal hourlyRate = GetHourlyRate(vehicleType);
            decimal dailyCap = GetDailyCap(vehicleType);

            baseFee = billableHours * hourlyRate;

            if (baseFee > dailyCap)
                baseFee = dailyCap;

            // Overnight
            if (checkIn.Date != checkOut.Date ||
                checkOut.Hour >= OvernightHourThreshold)
            {
                overnightFee = OvernightFlatFee;
            }

            // Surcharge
            if (isHoliday)
            {
                surcharge = baseFee * HolidaySurchargeRate;
            }
            else if (checkIn.DayOfWeek == DayOfWeek.Saturday ||
                     checkIn.DayOfWeek == DayOfWeek.Sunday)
            {
                surcharge = baseFee * WeekendSurchargeRate;
            }

            // Discount
            discount =
                (baseFee + surcharge) *
                GetDiscountRate(membership);
        }

        decimal total =
            baseFee +
            surcharge -
            discount +
            overnightFee +
            lostTicketPenalty;

        if (total < 0)
            total = 0;

        return new ParkingFeeResult
        {
            BaseFee = baseFee,
            SurchargeAmount = surcharge,
            DiscountAmount = discount,
            LostTicketPenalty = lostTicketPenalty,
            TotalFee = total,
            Breakdown =
                $"Base Fee: {baseFee} KHR, " +
                $"Surcharge: {surcharge} KHR, " +
                $"Discount: {discount} KHR, " +
                $"Overnight Fee: {overnightFee} KHR, " +
                $"Lost Ticket Penalty: {lostTicketPenalty} KHR, " +
                $"Total: {total} KHR"
        };
    }

    private static decimal GetHourlyRate(
        VehicleType vehicleType)
    {
        return vehicleType switch
        {
            VehicleType.Motorcycle => MotorcycleRatePerHour,
            VehicleType.Car => CarRatePerHour,
            VehicleType.SUV => SuvRatePerHour,
            _ => throw new ArgumentOutOfRangeException(
                nameof(vehicleType))
        };
    }

    private static decimal GetDailyCap(
        VehicleType vehicleType)
    {
        return vehicleType switch
        {
            VehicleType.Motorcycle => MotorcycleDailyCap,
            VehicleType.Car => CarDailyCap,
            VehicleType.SUV => SuvDailyCap,
            _ => throw new ArgumentOutOfRangeException(
                nameof(vehicleType))
        };
    }

    private static decimal GetDiscountRate(
        MembershipTier membership)
    {
        return membership switch
        {
            MembershipTier.Guest => 0m,
            MembershipTier.Silver => SilverDiscountRate,
            MembershipTier.Gold => GoldDiscountRate,
            MembershipTier.Platinum => PlatinumDiscountRate,
            _ => 0m
        };
    }
}