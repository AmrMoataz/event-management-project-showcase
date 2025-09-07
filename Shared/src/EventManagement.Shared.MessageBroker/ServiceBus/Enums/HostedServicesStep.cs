namespace EventManagement.Shared.MessageBroker.ServiceBus.Enums
{
	public enum HostedServiceStep
	{
		Received,
		Parsing,
		Processing,
		Done,
		Failed
	}

	public enum JobExecutionStep
	{
		Starting,
		Executing,
		Stopping
	}
	public enum MethodExecutionStep
	{
		Begin,
		End,
		Error
	}
}
