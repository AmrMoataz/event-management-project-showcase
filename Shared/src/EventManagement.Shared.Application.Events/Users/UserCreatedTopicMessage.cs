using EventManagement.Shared.Application.Events.BaseMessages;

namespace EventManagement.Shared.Application.Events.Users
{
	public class UserCreatedTopicMessage : BaseTopicMessage<UserActionsEnum>
	{
		public string UserId { get; set; }
		public string UserName { get; set; }
		public List<string> UserEmails { get; set; }
		public string Password { get; set; }
	}
}
