using TripTogether.Modules.Identity;
using TripTogether.Modules.Catalog;
using TripTogether.Modules.Trips;
using TripTogether.Modules.Collaboration;
using TripTogether.Modules.Planning;
using TripTogether.Modules.Finance;
using TripTogether.Modules.Lodging;
using TripTogether.Modules.Notifications;
using TripTogether.Api.Extensions;
using Xunit;

namespace TripTogether.ArchitectureTests;

public sealed class ModuleBoundaryTests
{
    [Fact]
    public void AllEightModulesOwnUniqueSchemas()
    {
        var descriptors = ModuleRegistry.Descriptors;
        Assert.Equal(8, descriptors.Count);
        Assert.Equal(8, descriptors.Select(x => x.Schema).Distinct().Count());
        Assert.Equal(8, descriptors.Select(x => x.Name).Distinct().Count());
    }

    [Fact]
    public void ModulesDoNotReferenceEachOtherOrApiHost()
    {
        Type[] markers = [
            typeof(IdentityModule), typeof(CatalogModule), typeof(TripsModule), typeof(CollaborationModule), typeof(PlanningModule), typeof(FinanceModule), typeof(LodgingModule), typeof(NotificationsModule)
        ];
        foreach (var marker in markers)
        {
            var dependencies = marker.Assembly.GetReferencedAssemblies();
            Assert.DoesNotContain(dependencies, x =>
                x.Name?.StartsWith("TripTogether.Modules.", StringComparison.Ordinal) == true ||
                x.Name == "TripTogether.Api");
        }
    }
}
