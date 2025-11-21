using Fintranet.Domain;

namespace Fintranet.Rules;

public interface ITollRuleRepository
{
    IReadOnlyList<TollRate> GetRates();
    bool IsTollFreeVehicle(VehicleType vehicleType);
    bool IsTollFreeDate(DateTime date);
}