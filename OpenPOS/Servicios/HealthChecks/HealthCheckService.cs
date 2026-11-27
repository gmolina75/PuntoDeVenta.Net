using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.HealthChecks
{
    public class HealthCheckService
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        public HealthCheckService(string connectionString)
        {
            _connectionString = connectionString;
            _logger = LoggerFactory.CreateLogger<HealthCheckService>();
        }

        public async Task<HealthCheckSummary> CheckAllAsync()
        {
            var results = new List<HealthCheckResult>();

            results.Add(await CheckDatabaseAsync());
            results.Add(await CheckDiskSpaceAsync());
            results.Add(await CheckNetworkAsync());
            results.Add(await CheckCpuUsageAsync());

            var allHealthy = results.TrueForAll(r => r.Status == HealthStatus.Healthy);

            return new HealthCheckSummary
            {
                Status = allHealthy ? HealthStatus.Healthy : HealthStatus.Degraded,
                Checks = results,
                Timestamp = DateTime.UtcNow
            };
        }

        public async Task<HealthCheckResult> CheckDatabaseAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                
                using var command = new SqlCommand("SELECT 1", connection);
                await command.ExecuteScalarAsync();

                return new HealthCheckResult
                {
                    Name = "Database",
                    Status = HealthStatus.Healthy,
                    Message = "Conexión exitosa"
                };
            }
            catch (Exception ex)
            {
                return new HealthCheckResult
                {
                    Name = "Database",
                    Status = HealthStatus.Unhealthy,
                    Message = ex.Message
                };
            }
        }

        public async Task<HealthCheckResult> CheckDiskSpaceAsync()
        {
            try
            {
                var drive = new DriveInfo(Path.GetPathRoot(Environment.CurrentDirectory));
                var freeBytes = drive.AvailableFreeSpace;
                var totalBytes = drive.TotalSize;
                var percentage = (double)freeBytes / totalBytes * 100;

                var status = percentage > 10 ? HealthStatus.Healthy : 
                            percentage > 5 ? HealthStatus.Degraded : HealthStatus.Unhealthy;

                return new HealthCheckResult
                {
                    Name = "Disk Space",
                    Status = status,
                    Message = $"{percentage:F2}% libre ({freeBytes / 1024 / 1024} MB)",
                    Data = new Dictionary<string, object>
                    {
                        ["FreeMB"] = freeBytes / 1024 / 1024,
                        ["TotalMB"] = totalBytes / 1024 / 1024,
                        ["Percentage"] = percentage
                    }
                };
            }
            catch (Exception ex)
            {
                return new HealthCheckResult
                {
                    Name = "Disk Space",
                    Status = HealthStatus.Unknown,
                    Message = ex.Message
                };
            }
        }

        public async Task<HealthCheckResult> CheckNetworkAsync()
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync("8.8.8.8", 3000);

                var status = reply.Status == IPStatus.Success ? HealthStatus.Healthy : HealthStatus.Unhealthy;

                return new HealthCheckResult
                {
                    Name = "Network",
                    Status = status,
                    Message = reply.Status == IPStatus.Success ? "Conectado" : "Sin conexión",
                    Data = new Dictionary<string, object>
                    {
                        ["LatencyMs"] = reply.RoundtripTime
                    }
                };
            }
            catch (Exception ex)
            {
                return new HealthCheckResult
                {
                    Name = "Network",
                    Status = HealthStatus.Unknown,
                    Message = ex.Message
                };
            }
        }

        public async Task<HealthCheckResult> CheckCpuUsageAsync()
        {
            try
            {
                var cpuCounter = new System.Diagnostics.PerformanceCounter("Processor", "% Processor Time", "_Total");
                var usage = cpuCounter.NextValue();

                var status = usage < 80 ? HealthStatus.Healthy :
                            usage < 95 ? HealthStatus.Degraded : HealthStatus.Unhealthy;

                return new HealthCheckResult
                {
                    Name = "CPU",
                    Status = status,
                    Message = $"{usage:F2}% uso",
                    Data = new Dictionary<string, object>
                    {
                        ["UsagePercent"] = usage
                    }
                };
            }
            catch (Exception ex)
            {
                return new HealthCheckResult
                {
                    Name = "CPU",
                    Status = HealthStatus.Unknown,
                    Message = ex.Message
                };
            }
        }
    }

    public enum HealthStatus
    {
        Healthy,
        Unhealthy,
        Degraded,
        Unknown
    }

    public class HealthCheckResult
    {
        public string Name { get; set; } = "";
        public HealthStatus Status { get; set; }
        public string Message { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public Dictionary<string, object>? Data { get; set; }
    }

    public class HealthCheckSummary
    {
        public HealthStatus Status { get; set; }
        public List<HealthCheckResult> Checks { get; set; } = new List<HealthCheckResult>();
        public DateTime Timestamp { get; set; }
    }

    internal static class LoggerFactory
    {
        public static ILogger CreateLogger<T>() => new Logger<T>();
    }

    public interface ILogger
    {
        void Log(LogLevel level, string message);
        void LogError(Exception ex, string message);
    }

    public class Logger<T> : ILogger
    {
        public void Log(LogLevel level, string message)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{typeof(T).Name}] {level}: {message}");
        }

        public void LogError(Exception ex, string message)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{typeof(T).Name}] ERROR: {message}\n{ex}");
        }
    }

    public enum LogLevel
    {
        Debug,
        Information,
        Warning,
        Error
    }
}