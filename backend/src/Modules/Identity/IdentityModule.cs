using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Identity;

public static class IdentityModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Identity", "identity");
}
