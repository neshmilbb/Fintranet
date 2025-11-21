
using Fintranet.Rules;
using Fintranet.Services;

namespace Fintranet;

class Program
{
    static void Main()
    {
        var repo = new InMemoryTollRuleRepository();
        var calculator = new CongestionTaxCalculator(repo);

        var vehicle = new Domain.Car();

        var passes = new List<DateTime>
        {
            DateTime.Parse("2013-02-08 06:20:00"),
            DateTime.Parse("2013-02-08 06:45:00"),
            DateTime.Parse("2013-02-08 07:30:00"),
            DateTime.Parse("2013-02-08 16:00:00"),
        };

        var tax = calculator.GetTax(vehicle, passes);

        Console.WriteLine($"Total Tax: {tax} SEK");
    }
}