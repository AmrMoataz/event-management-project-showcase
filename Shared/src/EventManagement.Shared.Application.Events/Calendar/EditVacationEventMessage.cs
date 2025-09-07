using EventManagement.Shared.Application.Events.Calendar.VacationMessages;

namespace EventManagement.Shared.Application.Events.Calendar
{
	public class EditVacationEventMessage : VacationTopicMessage
	{
		public string EmployeeId { get; set; }
		public string Name { get; set; }
		public List<string> Emails { get; set; }
	}
}
