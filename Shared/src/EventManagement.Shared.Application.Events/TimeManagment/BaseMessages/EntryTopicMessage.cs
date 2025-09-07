using EventManagement.Shared.Application.Events.BaseMessages;

namespace EventManagement.Shared.Application.Events.TimeManagment.BaseMessages
{
	public class EntryTopicMessage : BaseTopicMessage<EntryActionsEnum>
	{
		public string EntryId { get; set; }
	}
}
