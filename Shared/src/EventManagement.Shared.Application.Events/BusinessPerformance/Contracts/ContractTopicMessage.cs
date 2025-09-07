using EventManagement.Shared.Application.Events.BaseMessages;

namespace EventManagement.Shared.Application.Events.BusinessPerformance.Contracts
{
	public class ContractTopicMessage : BaseTopicMessage<ContractActionsEnum>
	{
		public string ContractId { get; set; }
	}
}
