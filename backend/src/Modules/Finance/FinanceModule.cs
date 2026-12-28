using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Finance;

public static class FinanceModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Finance", "finance");
}
