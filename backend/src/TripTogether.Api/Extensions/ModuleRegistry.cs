using TripTogether.Modules.Identity;
using TripTogether.Modules.Catalog;
using TripTogether.Modules.Trips;
using TripTogether.Modules.Collaboration;
using TripTogether.Modules.Planning;
using TripTogether.Modules.Finance;
using TripTogether.Modules.Lodging;
using TripTogether.Modules.Notifications;
using TripTogether.Shared.Contracts;

namespace TripTogether.Api.Extensions;

public static class ModuleRegistry
{
    public static IReadOnlyList<ModuleDescriptor> Descriptors { get; } = Array.AsReadOnly<ModuleDescriptor>(
    [
        IdentityModule.Descriptor,
        CatalogModule.Descriptor,
        TripsModule.Descriptor,
        CollaborationModule.Descriptor,
        PlanningModule.Descriptor,
        FinanceModule.Descriptor,
        LodgingModule.Descriptor,
        NotificationsModule.Descriptor
    ]);
}
