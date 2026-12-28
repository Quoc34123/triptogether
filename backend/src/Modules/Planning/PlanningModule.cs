using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Planning;

public static class PlanningModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Planning", "planning");
}
