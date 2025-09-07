using MediatR;

namespace EventManagement.Shared.Application.Events.BaseMessages.Interfaces
{
	public interface ITopicMessage<T, R> : IRequest<R>, ITenantMessage
	{
		public T EventAction { get; set; }
	}

	public interface ITopicMessage<T> : IRequest, ITenantMessage
	{
		public T EventAction { get; set; }
	}
}
