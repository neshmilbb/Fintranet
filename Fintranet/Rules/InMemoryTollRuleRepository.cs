using Fintranet.Domain;

namespace Fintranet.Rules;

public class InMemoryTollRuleRepository : ITollRuleRepository
{
     private static readonly List<TollRate> Rates = new()
    {
        new TollRate { Start = TimeSpan.Parse("06:00"), End = TimeSpan.Parse("06:29"), Amount = 8 },
        new TollRate { Start = TimeSpan.Parse("06:30"), End = TimeSpan.Parse("06:59"), Amount = 13 },
        new TollRate { Start = TimeSpan.Parse("07:00"), End = TimeSpan.Parse("07:59"), Amount = 18 },
        new TollRate { Start = TimeSpan.Parse("08:00"), End = TimeSpan.Parse("08:29"), Amount = 13 },
        new TollRate { Start = TimeSpan.Parse("08:30"), End = TimeSpan.Parse("14:59"), Amount = 8 },
        new TollRate { Start = TimeSpan.Parse("15:00"), End = TimeSpan.Parse("15:29"), Amount = 13 },
        new TollRate { Start = TimeSpan.Parse("15:30"), End = TimeSpan.Parse("16:59"), Amount = 18 },
        new TollRate { Start = TimeSpan.Parse("17:00"), End = TimeSpan.Parse("17:59"), Amount = 13 },
        new TollRate { Start = TimeSpan.Parse("18:00"), End = TimeSpan.Parse("18:29"), Amount = 8 },
        // 18:30–05:59 → 0 ( GetTollFee handle in)
    };

    private static readonly HashSet<VehicleType> TollFreeVehicles = new()
    {
        VehicleType.Motorcycle
    };

    public IReadOnlyList<TollRate> GetRates() => Rates;

    public bool IsTollFreeVehicle(VehicleType vehicleType)
        => TollFreeVehicles.Contains(vehicleType);

    public bool IsTollFreeDate(DateTime date)
    {
        if (date.DayOfWeek == DayOfWeek.Saturday ||
            date.DayOfWeek == DayOfWeek.Sunday)
            return true;

        if (date.Month == 7) return true; // The whole of July is free.

        // Holidays of the year 2013
        var month = date.Month;
        var day = date.Day;

        return (month, day) switch
        {
            (1, 1) => true,
            (3, 28) or (3, 29) => true,
            (4, 1) or (4, 30) => true,
            (5, 1) or (5, 8) or (5, 9) => true,
            (6, 5) or (6, 6) or (6, 21) => true,
            (11, 1) => true,
            (12, 24) or (12, 25) or (12, 26) or (12, 31) => true,
            _ => false
        };
    }
}