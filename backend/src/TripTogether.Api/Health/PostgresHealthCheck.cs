using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace TripTogether.Api.Health;

public sealed class PostgresHealthCheck(IConfiguration configuration) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var connectionString = configuration.GetConnectionString("Postgres");
        if (string.IsNullOrWhiteSpace(connectionString))
            return HealthCheckResult.Unhealthy("PostgreSQL is not configured.");

        try
        {
            var options = new NpgsqlConnectionStringBuilder(connectionString)
            {
                Timeout = 3,
                CommandTimeout = 3
            };
            await using var connection = new NpgsqlConnection(options.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new NpgsqlCommand("SELECT 1", connection);
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return result is int value && value == 1
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy("PostgreSQL is not ready.");
        }
        catch (Exception error) when (error is NpgsqlException or ArgumentException or InvalidOperationException)
        {
            // Keep credentials and exception details out of public health responses.
            return HealthCheckResult.Unhealthy("PostgreSQL is not ready.");
        }
    }
}
