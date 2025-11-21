namespace Fintranet.Domain;

public class Car : IVehicle
{
    public VehicleType Type => VehicleType.Car;
}

public enum VehicleType
{
    Car,
    Motorcycle
}