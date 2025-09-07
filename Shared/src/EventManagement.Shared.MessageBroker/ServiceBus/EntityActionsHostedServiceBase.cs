using Azure.Messaging.ServiceBus;
using EventManagement.Shared.MessageBroker.ServiceBus.Configuration;
using EventManagement.Shared.MessageBroker.ServiceBus.ConnectionWorker;
using EventManagement.Shared.MessageBroker.ServiceBus.Converters;
using EventManagement.Shared.MessageBroker.ServiceBus.ServiceHandler;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EventManagement.Shared.MessageBroker.ServiceBus
{
	public abstract class EntityActionsHostedServiceBase<THostedService, TTopicMessage> : TopicHostedServiceBase<THostedService>
	{
		private readonly IBinaryConverter _binaryConverter;
		private readonly IServiceScopeFactory _serviceScopeFactory;

		protected IMediator _mediatr;

		protected EntityActionsHostedServiceBase(ILogger<TopicHostedServiceBase<THostedService>> logger,
			TopicHostedServiceConfiguration<THostedService> hostedServiceConfiguration,
			IServiceBusConnectionWorker serviceBusConnectionWorker,
			ServiceBusClient serviceBusClient,
			IBinaryConverter binaryConverter,
			IServiceScopeFactory serviceScopeFactory)
			: base(logger, hostedServiceConfiguration, serviceBusConnectionWorker, serviceBusClient)
		{
			_binaryConverter = binaryConverter ?? throw new ArgumentNullException(nameof(binaryConverter));
			_serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException(nameof(serviceScopeFactory));
		}

		protected override async Task HandleMessageAsync(ProcessMessageEventArgs args)
		{
			using var _ = _logger.BeginScope("Event Hosted Service {HostedService}", GetType().Name);
			var message = _binaryConverter.BinaryToObject<TTopicMessage>(args.Message.Body.ToArray());
			var scope = _serviceScopeFactory.CreateScope();
			_mediatr = scope.ServiceProvider.GetRequiredService<IMediator>();
			await _mediatr.Send(message);
		}
	}
}
