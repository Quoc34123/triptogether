using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Catalog;

public static class CatalogModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Catalog", "catalog");
}
