using Microsoft.AspNetCore.Mvc;
using TripTogether.Shared.Contracts;

namespace TripTogether.Api.Controllers;

[ApiController]
[Route("api/system")]
public sealed class SystemController(IReadOnlyList<ModuleDescriptor> modules) : ControllerBase
{
    [HttpGet("modules")]
    public IReadOnlyList<ModuleDescriptor> GetModules() => modules;
}
