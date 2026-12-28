using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Lodging;

public static class LodgingModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Lodging", "lodging");
}
