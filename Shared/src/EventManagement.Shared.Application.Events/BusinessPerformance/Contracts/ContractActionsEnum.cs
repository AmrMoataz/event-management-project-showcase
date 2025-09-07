namespace EventManagement.Shared.Application.Events.BusinessPerformance.Contracts
{
	[Flags]
	public enum ContractActionsEnum
	{
		Created = 0,
		Activated = 1,
		Deactivated = 2,
		Invoice = 3,
		ProgressNotification = 4,
	}
}
