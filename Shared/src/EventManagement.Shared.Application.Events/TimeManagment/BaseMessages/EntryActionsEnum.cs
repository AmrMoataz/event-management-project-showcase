namespace EventManagement.Shared.Application.Events.TimeManagment.BaseMessages
{
	[Flags]
	public enum EntryActionsEnum
	{
		Stopped = 1,
		Started = 2,
		Added = 4,
		Edited = 8,
		Deleted = 16,
	}
}
