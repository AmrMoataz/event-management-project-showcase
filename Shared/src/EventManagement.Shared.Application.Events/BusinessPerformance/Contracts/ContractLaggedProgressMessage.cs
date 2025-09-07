using EventManagement.Shared.Application.Events.BaseMessages;

namespace EventManagement.Shared.Application.Events.BusinessPerformance.Contracts
{
	public class ContractLaggedProgressMessage : BaseTopicMessage<ContractActionsEnum>
	{
		public double ProgressLagThreshold { get; set; }
		public string EmailSubject { get; set; }
	}
}
