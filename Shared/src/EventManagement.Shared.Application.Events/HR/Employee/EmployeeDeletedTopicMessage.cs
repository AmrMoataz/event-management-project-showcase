using EventManagement.Shared.Application.Events.BaseMessages;

namespace EventManagement.Shared.Application.Events.HR.Employee
{
	public class EmployeeDeletedTopicMessage : BaseTopicMessage<EmployeeActionsEnum>
	{
		public string UserId { get; set; }
	}
}
