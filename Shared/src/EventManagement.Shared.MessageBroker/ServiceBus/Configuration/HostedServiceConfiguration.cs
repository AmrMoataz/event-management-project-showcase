namespace EventManagement.Shared.MessageBroker.ServiceBus.Configuration
{
	public class HostedServiceConfiguration<T> : IHostedServiceConfiguration<T>
	{
		public int MaxConcurrentCalls { get; set ; }
		public string ServiceName { get; set; }
	}
}
