using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TripTogether.Api.Health;

public static class HealthResponse
{
    public static Task WriteAsync(HttpContext http, HealthReport report) =>
        http.Response.WriteAsJsonAsync(new { status = report.Status.ToString() });
}
