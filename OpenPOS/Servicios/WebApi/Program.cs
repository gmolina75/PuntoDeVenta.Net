using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using OpenPOS.Servicios.WebApi.Controllers;
using OpenPOS.Servicios.HealthChecks;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "OpenPOS API", Version = "v1" });
});

// Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database")
    .AddCheck<DiskSpaceHealthCheck>("disk-space")
    .AddCheck<NetworkHealthCheck>("network")
    .AddCheck<CpuHealthCheck>("cpu");

// Configure HTTPS
builder.Urls.Add("https://localhost:5001");

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/api/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration.ToString(),
                data = e.Value.Data
            }),
            timestamp = DateTime.UtcNow
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(result, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        }));
    }
});

app.Run();

// Health Check implementations
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly string _connectionString;

    public DatabaseHealthCheck()
    {
        _connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["OpenPOS"]?.ConnectionString 
            ?? "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=OpenPOS;Integrated Security=True";
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using var connection = new System.Data.SqlClient.SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            using var command = new System.Data.SqlClient.SqlCommand("SELECT 1", connection);
            await command.ExecuteScalarAsync(cancellationToken);
            return HealthCheckResult.Healthy("Conexión exitosa a la base de datos");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Error de conexión a la base de datos", ex);
        }
    }
}

public class DiskSpaceHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var drive = new System.IO.DriveInfo(System.IO.Path.GetPathRoot(Environment.CurrentDirectory));
            var freeBytes = drive.AvailableFreeSpace;
            var totalBytes = drive.TotalSize;
            var percentage = (double)freeBytes / totalBytes * 100;

            var status = percentage > 10 ? HealthStatus.Healthy : 
                        percentage > 5 ? HealthStatus.Degraded : HealthStatus.Unhealthy;

            return Task.FromResult(new HealthCheckResult(status, $"{percentage:F2}% libre ({freeBytes / 1024 / 1024} MB de {totalBytes / 1024 / 1024} MB)"));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Error verificando espacio en disco", ex));
        }
    }
}

public class NetworkHealthCheck : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using var ping = new System.Net.NetworkInformation.Ping();
            var reply = await ping.SendPingAsync("8.8.8.8", 3000);

            var status = reply.Status == System.Net.NetworkInformation.IPStatus.Success ? HealthStatus.Healthy : HealthStatus.Unhealthy;
            var message = reply.Status == System.Net.NetworkInformation.IPStatus.Success ? "Conectado a internet" : "Sin conexión a internet";

            return new HealthCheckResult(status, message, new Dictionary<string, object> { { "LatencyMs", reply.RoundtripTime } });
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Error verificando red", ex);
        }
    }
}

public class CpuHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var cpuCounter = new System.Diagnostics.PerformanceCounter("Processor", "% Processor Time", "_Total");
            var usage = cpuCounter.NextValue();
            await Task.Delay(100, cancellationToken); // Wait for second sample
            usage = cpuCounter.NextValue();

            var status = usage < 80 ? HealthStatus.Healthy :
                        usage < 95 ? HealthStatus.Degraded : HealthStatus.Unhealthy;

            return Task.FromResult(new HealthCheckResult(status, $"{usage:F2}% uso CPU", new Dictionary<string, object> { { "UsagePercent", usage } }));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Error verificando CPU", ex));
        }
    }
}