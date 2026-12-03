using Serilog;
using Serilog.Events;
using System;
using System.IO;

namespace OpenPOS.Logging
{
    public static class SerilogHelper
    {
        private static Serilog.Core.Logger _logger;
        private static bool _configured = false;
        private static readonly object _lock = new object();

        public static Serilog.Core.Logger Logger
        {
            get
            {
                if (_logger == null)
                {
                    lock (_lock)
                    {
                        if (_logger == null)
                        {
                            Configure();
                        }
                    }
                }
                return _logger;
            }
        }

        public static void Configure(
            string logPath = null,
            LogEventLevel minLevel = LogEventLevel.Information,
            bool enableConsole = true)
        {
            if (_configured) return;

            lock (_lock)
            {
                if (_configured) return;

                var logsPath = logPath ?? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "OpenPOS", "logs", "openpos-.txt");

                var loggerConfig = new LoggerConfiguration()
                    .MinimumLevel.Is(minLevel)
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("System", LogEventLevel.Warning)
                    .Enrich.FromLogContext()
                    .Enrich.WithProperty("MachineName", Environment.MachineName)
                    .Enrich.WithProperty("ThreadId", System.Threading.Thread.CurrentThread.ManagedThreadId)
                    .Enrich.WithProperty("Application", "OpenPOS")
                    .Enrich.WithProperty("Version", "2026.1")
                    .WriteTo.File(
                        logsPath,
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30,
                        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}");

                if (enableConsole)
                {
                    loggerConfig.WriteTo.Console(
                        outputTemplate: "[{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}");
                }

                _logger = loggerConfig.CreateLogger();
                _configured = true;
            }
        }

        public static void ReConfigure(
            string logPath = null,
            LogEventLevel minLevel = LogEventLevel.Information,
            bool enableConsole = true)
        {
            lock (_lock)
            {
                if (_logger != null)
                {
                    Log.CloseAndFlush();
                }
                _configured = false;
                _logger = null;
                Configure(logPath, minLevel, enableConsole);
            }
        }

        public static void Flush()
        {
            if (_logger != null)
            {
                Log.CloseAndFlush();
            }
        }
    }
}