namespace TripTogether.Shared.Contracts;

/// <summary>Public metadata identifying a module and its owned PostgreSQL schema.</summary>
public sealed record ModuleDescriptor(string Name, string Schema);
