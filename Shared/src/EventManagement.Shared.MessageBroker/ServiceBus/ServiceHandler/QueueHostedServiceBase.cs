using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using EventManagement.Shared.MessageBroker.ServiceBus.Configuration;
using EventManagement.Shared.MessageBroker.ServiceBus.ConnectionWorker;

namespace EventManagement.Shared.MessageBroker.ServiceBus.ServiceHandler
{
	public abstract class QueueHostedServiceBase<T> : HostedServiceBase<T>
	{
		private readonly IServiceBusConnectionWorker _serviceBusConnectionWorker;
		private readonly ServiceBusClient _serviceBusClient;

		public QueueHostedServiceBase(ILogger<HostedServiceBase<T>> logger,
			QueueHostedServiceConfiguration<T> hostedServiceConfiguration,
			IServiceBusConnectionWorker serviceBusConnectionWorker,
			ServiceBusClient serviceBusClient) : base(logger, hostedServiceConfiguration)
		{
			_serviceBusConnectionWorker = serviceBusConnectionWorker ?? throw new ArgumentNullException(nameof(serviceBusConnectionWorker));
			_serviceBusClient = serviceBusClient ?? throw new ArgumentNullException(nameof(serviceBusClient));

		}

		protected override async Task<ServiceBusProcessor> CreateServiceBusProcessorAsync()
		{
			var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
			if (environment != "Local") await _serviceBusConnectionWorker.CreateQueueIfNotExist(_serviceName);

			var serviceBusProcessorOptions = new ServiceBusProcessorOptions()
			{
				MaxConcurrentCalls = _maxConcurrentCalls,
			};

			return _serviceBusClient.CreateProcessor(_serviceName, serviceBusProcessorOptions);
		}
	}
}
