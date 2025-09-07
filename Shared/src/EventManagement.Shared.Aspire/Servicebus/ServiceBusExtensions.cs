using Aspire.Hosting.Azure;
using System.Reflection;

namespace EventManagement.Shared.Aspire.Servicebus
{
	public static class ServiceBusExtensions
	{
		public static IResourceBuilder<AzureServiceBusResource> AddServiceBusEmulator(this IDistributedApplicationBuilder builder)
		{
			var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			var configPath = Path.Combine(assemblyPath, "Servicebus", "servicebus-config.json");
			return builder.AddAzureServiceBus("eventmanagement-servicebus").RunAsEmulator(
								 emulator =>
								 {
									 emulator.WithConfigurationFile(configPath);
		
								 });

		}
	}
}
