namespace EventManagement.Shared.MessageBroker.ServiceBus.Configuration
{
	public class TopicHostedServiceConfiguration<T> : HostedServiceConfiguration<T>
	{
		public string SubscriptionName { get; set; }
		public Dictionary<string, object> Filters { get; set; } = new Dictionary<string, object>();
	}
}
