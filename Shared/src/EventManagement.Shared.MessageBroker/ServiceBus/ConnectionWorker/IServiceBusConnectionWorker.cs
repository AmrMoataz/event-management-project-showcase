using System.Threading.Tasks;

namespace EventManagement.Shared.MessageBroker.ServiceBus.ConnectionWorker
{
	public interface IServiceBusConnectionWorker
	{
		Task CreateQueueIfNotExist(string queueName);
		Task CreateTopicIfNotExist(string topicName);
		Task CreateTopicWithSubscriptionIfNotExistAsync(string topicName, string subscriptionName, Dictionary<string, object>? ruleFilters = null);
	}
}