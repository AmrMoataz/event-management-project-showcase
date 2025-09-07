using EventManagement.Shared.Application.Events.BaseMessages;

namespace EventManagement.Shared.Application.Events.Calendar.VacationMessages
{
	public class VacationTopicMessage : BaseTopicMessage<VacationActionsEnum>
	{
		public string VacationId { get; set; }
	}
}
