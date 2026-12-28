using TripTogether.Shared.Contracts;

namespace TripTogether.Modules.Notifications;

public static class NotificationsModule
{
    public static ModuleDescriptor Descriptor { get; } = new("Notifications", "notifications");
}
