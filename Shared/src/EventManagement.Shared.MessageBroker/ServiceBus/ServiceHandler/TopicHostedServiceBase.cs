using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using EventManagement.Shared.MessageBroker.ServiceBus.Configuration;
using EventManagement.Shared.MessageBroker.ServiceBus.ConnectionWorker;

namespace EventManagement.Shared.MessageBroker.ServiceBus.ServiceHandler
{
	public abstract class TopicHostedServiceBase<T> : HostedServiceBase<T>
	{
		protected readonly string _subscriptionName;
		protected readonly ILogger<TopicHostedServiceBase<T>> _logger;
		private readonly Dictionary<string, object> _filters;

		private readonly IServiceBusConnectionWorker _serviceBusConnectionWorker;
		private readonly ServiceBusClient _serviceBusClient;

		public TopicHostedServiceBase(ILogger<TopicHostedServiceBase<T>> logger,
			TopicHostedServiceConfiguration<T> hostedServiceConfiguration,
			IServiceBusConnectionWorker serviceBusConnectionWorker,
			ServiceBusClient serviceBusClient) : base(logger, hostedServiceConfiguration)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_serviceBusConnectionWorker = serviceBusConnectionWorker ?? throw new ArgumentNullException(nameof(serviceBusConnectionWorker));
			_subscriptionName = hostedServiceConfiguration.SubscriptionName ?? throw new ArgumentNullException(nameof(hostedServiceConfiguration.SubscriptionName));
			_serviceBusClient = serviceBusClient ?? throw new ArgumentNullException(nameof(serviceBusClient));
			_filters = hostedServiceConfiguration.Filters ?? throw new ArgumentNullException(nameof(hostedServiceConfiguration.Filters));
		}

		protected override async Task<ServiceBusProcessor> CreateServiceBusProcessorAsync()
		{
			var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
			if (environment != "Local") await _serviceBusConnectionWorker.CreateTopicWithSubscriptionIfNotExistAsync(_serviceName, _subscriptionName, _filters);

			var serviceBusProcessorOptions = new ServiceBusProcessorOptions()
			{
				MaxConcurrentCalls = _maxConcurrentCalls,
			};

			return _serviceBusClient.CreateProcessor(_serviceName, _subscriptionName, serviceBusProcessorOptions);
		}
	}
}
