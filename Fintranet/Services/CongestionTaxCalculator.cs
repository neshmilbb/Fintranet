using Fintranet.Rules;
using Fintranet.Domain;

namespace Fintranet.Services;

public class CongestionTaxCalculator(ITollRuleRepository rules)
{
    public int GetTax(IVehicle vehicle, List<DateTime> dates)
    {
        if (!dates.Any())
            return 0;

        if (rules.IsTollFreeVehicle(vehicle.Type))
            return 0;

        var sortedDates = dates.OrderBy(d => d).ToList();

        var intervalStart = sortedDates[0];
        var maxFeeInInterval = GetTollFee(intervalStart);
        var totalFee = 0;

        foreach (var date in sortedDates)
        {
            var minutes = (date - intervalStart).TotalMinutes;
            var fee = GetTollFee(date);

            if (minutes < 60)
            {
                if (fee > maxFeeInInterval)
                    maxFeeInInterval = fee;
            }
            else
            {
                totalFee += maxFeeInInterval;
                intervalStart = date;
                maxFeeInInterval = fee;
            }
        }

        totalFee += maxFeeInInterval;

        return Math.Min(totalFee, 60);
    }

    private int GetTollFee(DateTime date)
    {
        if (rules.IsTollFreeDate(date))
            return 0;

        var time = date.TimeOfDay;

        var rate = rules.GetRates()
            .FirstOrDefault(r => time >= r.Start && time <= r.End);

        return rate?.Amount ?? 0;
    }
}