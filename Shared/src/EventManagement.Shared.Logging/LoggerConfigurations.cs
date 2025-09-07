using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Extensions.Hosting;

namespace EventManagement.Shared.Logging
{
	public static class LoggerConfigurations
	{
		public static IHostBuilder ConfigureSerilog(this IHostBuilder hostbuilder, string applicationName)
		{
			return hostbuilder.ConfigureLogging((HostBuilderContext, loggingBuilder) =>
			{
				var serilogLogger = CreateSerilogLogger(applicationName); ;
				Log.Logger = serilogLogger;
				loggingBuilder.AddSerilog(serilogLogger, dispose: true);
			})
			.UseSerilog();
		}

		public static ReloadableLogger CreateSerilogLogger(string applicationName)
		{
			var serilogConfig = CreateSerilogConfiguration(applicationName);
			var serilogLogger = serilogConfig.CreateBootstrapLogger();
			return serilogLogger;
		}

		public static LoggerConfiguration CreateSerilogConfiguration(string applicationName)
		{
			var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? throw new ArgumentNullException("ASPNETCORE_ENVIRONMENT is not set");

			var loggerConfiguration = new LoggerConfiguration();

			var configuration = new ConfigurationBuilder()
				.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
				.AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: true)
				.AddEnvironmentVariables()
				.Build();

			loggerConfiguration = loggerConfiguration.ReadFrom.Configuration(configuration);

			loggerConfiguration.Enrich.WithProperty("environment", environmentName ?? "EnvironmentName not set, check the application settings");
			loggerConfiguration.Enrich.WithProperty("application", applicationName ?? "ApplicationName not set, check the application settings");

			return loggerConfiguration;
		}
	}
}
