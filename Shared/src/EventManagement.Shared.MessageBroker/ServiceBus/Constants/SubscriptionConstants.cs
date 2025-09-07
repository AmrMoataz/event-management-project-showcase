namespace EventManagement.Shared.MessageBroker.ServiceBus.Constants
{
	public static class EmployeeSubscriptions
	{
		public static string EMPLOYEE_INVITATION = "invitation-generation";
	}

	public static class VacationSubscriptions
	{
		public static string VACATION_REVIEW = "vacation-review";

		public static string VACATION_REQUEST = "vacation-request";

		public static string ADD_VACATION_EVENT = "add-vacation-event"; 

		public static string DELETE_VACATION_EVENT = "delete-vacation-event"; 

		public static string EDIT_VACATION_EVENT = "edit-vacation-event";
	}

	public static class PermissionGroupSubscriptions
	{
		public static string PERMISSION_GROUP_MODIFIED = "permission-group-modified";
	}

	public static class UserPermissionsSubscriptions
	{
		public static string USER_PERMISSION_MODIFIED = "user-permission-modified";
	}
}
