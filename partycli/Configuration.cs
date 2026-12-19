using CLI.Abstracions;
using Core.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NordVpn.Integration.Extensions;
using NordVpn.Integration.Options;
using partycli.Commands;
using partycli.Services;
using Repository.Cache.Extensions;
using Serilog;
using Serilog.Events;
using System;

namespace partycli
{
    public static class Configuration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.ConfigureOptions();
            services.RegisterLogging();
            services.AddCoreServiceConfiguration();
            services.RegisterCommands();
            services.AddNordVpnConfiguration();
            services.AddCacheConfiguration();
            services.AddTransient<IConsoleService, ConsoleService>();
            services.AddTransient<IHelpService, HelpService>();

            return services;
        }

        private static void RegisterCommands(this IServiceCollection services)
        {
            services.AddTransient<ICommandDispatcher, CommandDispatcher>();
            services.AddTransient<ICommand, ListServersCommand>();
            services.AddTransient<ICommand, StateCommand>();
        }

        private static void ConfigureOptions(this IServiceCollection services)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: false)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);
            services.Configure<NordVpnSettings>(
                configuration.GetSection("NordVpnSettings"));
        }

        public static void ConfigureLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.File(
                    path: "logs/partycli-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14,
                    fileSizeLimitBytes: 10 * 1024 * 1024,
                    rollOnFileSizeLimit: true,
                    outputTemplate:
                        "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} " +
                        "[{Level:u3}] [{SourceContext}] " +
                        "{Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }

        private static void RegisterLogging(this IServiceCollection services)
        {
            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.SetMinimumLevel(LogLevel.Debug);
                builder.AddSerilog(Log.Logger);
            });
        }
    }
}
