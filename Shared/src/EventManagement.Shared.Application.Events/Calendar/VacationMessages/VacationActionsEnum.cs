namespace EventManagement.Shared.Application.Events.Calendar.VacationMessages
{
	[Flags]
	public enum VacationActionsEnum
	{
		Requested = 1,
		Approved = 2,
		Rejected = 4,
		Deleted = 8,
		Edited = 16,
	}
}
