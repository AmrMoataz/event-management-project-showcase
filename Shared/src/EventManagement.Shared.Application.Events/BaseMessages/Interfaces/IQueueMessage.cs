using MediatR;

namespace EventManagement.Shared.Application.Events.BaseMessages.Interfaces
{
	public interface IQueueMessage : IRequest, ITenantMessage
	{

	}
}
