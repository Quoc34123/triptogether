using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Collaboration;

public static class CollaborationModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Collaboration", "collaboration");
}
