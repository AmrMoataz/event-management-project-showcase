using EventManagement.Shared.Application.Events.BaseMessages;
using EventManagement.Shared.Application.Events.Calendar.VacationMessages;

namespace EventManagement.Shared.Application.Events.HR.Vacations
{
	public class VacationDeletedTopicMessage : BaseTopicMessage<VacationActionsEnum>
	{
		public string VacationId { get; set; }
	}
}
