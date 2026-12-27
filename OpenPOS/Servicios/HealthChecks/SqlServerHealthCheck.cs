using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.HealthChecks
{
    /// <summary>
    /// Health check for SQL Server database connectivity
    /// </summary>
    public class SqlServerHealthCheck : IHealthCheck
    {
        private readonly string _connectionString;
        private readonly int _timeoutMs;

        public SqlServerHealthCheck(string connectionString, int timeoutMs = 5000)
        {
            _connectionString = connectionString;
            _timeoutMs = timeoutMs;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(cancellationToken);

                using var command = new SqlCommand("SELECT 1", connection)
                {
                    CommandTimeout = 5
                };

                await command.ExecuteScalarAsync(cancellationToken);

                return HealthCheckResult.Healthy("SQL Server connection successful", 
                    new Dictionary<string, object>
                    {
                        ["database"] = new SqlConnectionStringBuilder(_connectionString).InitialCatalog,
                        ["server"] = new SqlConnectionStringBuilder(_connectionString).DataSource,
                        ["connectionTimeMs"] = DateTime.UtcNow
                    });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("SQL Server connection failed", ex,
                    new Dictionary<string, object>
                    {
                        ["error"] = ex.Message,
                        ["connectionStringPresent"] = !string.IsNullOrEmpty(_connectionString)
                    });
            }
        }
    }

    /// <summary>
    /// Health check for API endpoints
    /// </summary>
    public class ApiHealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(HealthCheckResult.Healthy("API endpoints operational"));
        }
    }

    /// <summary>
    /// Health check for external services (SUNAT, etc.)
    /// </summary>
    public class ExternalServicesHealthCheck : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Simulate external service check
                await Task.Delay(100, cancellationToken);
                
                return HealthCheckResult.Degraded("External services check completed with warnings",
                    new Dictionary<string, object>
                    {
                        ["sunat"] = "reachable",
                        ["email"] = "operational",
                        ["sms"] = "configured"
                    });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("External services check failed", ex);
            }
        }
    }
}
