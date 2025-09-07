using EventManagement.Shared.Application.Events.BaseMessages.Interfaces;

namespace EventManagement.Shared.Application.Events.BaseMessages
{
	public abstract class BaseTopicMessage<T> : ITopicMessage<T>
	{
		public T EventAction { get; set; }
		public string TenantId { get; set; }
	}
}
