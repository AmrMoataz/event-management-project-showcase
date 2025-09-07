using EventManagement.Shared.Application.Events.BaseMessages.Interfaces;

namespace EventManagement.Shared.MessageBroker.ServiceBus.SenderContext
{
	public interface IServiceBusSenderContext
	{
		Task SendToQueueAsync<T>(T message, string queueName) where T : class, IQueueMessage;
		Task SendToTopicAsync<T>(T message, string topicName, Dictionary<string, object>? applicationProperties = null) where T : class, ITenantMessage;
	}
}
