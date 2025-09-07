namespace EventManagement.Shared.MessageBroker.ServiceBus.Configuration
{
	public interface IHostedServiceConfiguration
	{
		int MaxConcurrentCalls { get; set; }
		string ServiceName { get; set; }
	}

	public interface IHostedServiceConfiguration<out T> : IHostedServiceConfiguration
	{

	}
}
