using EventManagement.Shared.Application.Events.BaseMessages;

namespace EventManagement.Shared.Application.Events.HR.Employee
{
	public class EmployeeUpdatedTopicMessage : BaseTopicMessage<EmployeeActionsEnum>
	{
		public string UserId { get; set; }
		public List<string> Permissions { get; set; }
		public List<string> PermissionGroupIds { get; set; }
	}
}
