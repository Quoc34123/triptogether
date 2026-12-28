using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Trips;

public static class TripsModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Trips", "trips");
}
