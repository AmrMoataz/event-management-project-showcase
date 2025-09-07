using Azure.Messaging.ServiceBus;
using EventManagement.Shared.MessageBroker.ServiceBus.ConnectionWorker;
using EventManagement.Shared.MessageBroker.ServiceBus.SenderContext;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventManagement.Shared.MessageBroker.ServiceBus.Extensions
{
	public static class ServiceBusExtensions
	{
		public static IServiceCollection AddServiceBus(this IServiceCollection services, IConfiguration configuration, bool includeTenantId = false)
		{
			var serviceBusConnectionString = configuration.GetConnectionString("eventmanagement-servicebus") ?? throw new ArgumentNullException(nameof(configuration), @"Please provide ServiceBus connection string.");

			services.AddSingleton<IServiceBusConnectionWorker>(sp =>
			{
				return new ServiceBusConnectionWorker(serviceBusConnectionString);
			});

			services.AddSingleton<ServiceBusClient, ServiceBusClient>(sp =>
			{
				return new ServiceBusClient(serviceBusConnectionString);
			});

			services.AddSingleton<IServiceBusSenderContext, ServiceBusSenderContext>();

			return services;
		}
	}
}
