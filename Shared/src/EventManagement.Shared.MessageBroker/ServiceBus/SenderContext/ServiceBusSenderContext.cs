using Azure.Messaging.ServiceBus;
using EventManagement.Shared.Application.Events.BaseMessages.Interfaces;
using System.Collections.Concurrent;
using System.Text.Json;

namespace EventManagement.Shared.MessageBroker.ServiceBus.SenderContext
{
	public class ServiceBusSenderContext : IServiceBusSenderContext
	{
		private readonly ServiceBusClient _serviceBusClient;
		private readonly ConcurrentDictionary<string, ServiceBusSender> _senders;

		public ServiceBusSenderContext(ServiceBusClient serviceBusClient)
		{
			_serviceBusClient = serviceBusClient ?? throw new ArgumentNullException(nameof(serviceBusClient));
			_senders = new ConcurrentDictionary<string, ServiceBusSender>();
		}

		public async Task SendToQueueAsync<T>(T message, string queueName) where T : class, IQueueMessage
		{
			await SendMessageAsync(message, queueName);
		}

		public async Task SendToTopicAsync<T>(T message, string topicName, Dictionary<string, object>? applicationProperties = null) where T : class, ITenantMessage
		{
			await SendMessageAsync(message, topicName, applicationProperties);
		}

		private async Task SendMessageAsync<T>(T message, string channelname, Dictionary<string, object>? applicationProperties = null)
		{
			var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
			var completeChannelName = $"{channelname}-{environmentName.ToLower()}";

			if (!_senders.TryGetValue(completeChannelName, out var sender))
			{
				sender = _serviceBusClient.CreateSender(completeChannelName);
				_senders.TryAdd(channelname, sender);
			}

			var serializedMessage = JsonSerializer.Serialize(message);
			var serviceBusMessage = new ServiceBusMessage(serializedMessage);

			if (applicationProperties != null)
			{
				foreach (var applicationProperty in applicationProperties)
				{
					var propertyValue = applicationProperty.Value == DBNull.Value
					? string.Empty
					: applicationProperty.Value.ToString();
					serviceBusMessage.ApplicationProperties[applicationProperty.Key.Replace(" ", "").ToLower()] = propertyValue;
				}
			}

			await sender.SendMessageAsync(serviceBusMessage);
		}
	}
}
