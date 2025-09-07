namespace EventManagement.API.Responses
{
	public sealed record ErrorResponse(
		DateTime Timestamp,
		int StatusCode,
		string Exception,
		string Message,
		string Path);
}
