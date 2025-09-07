using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EventManagement.Shared.Domain.DomainExceptions
{
	public class EventManagementEntityNotFoundException : EventManagementException
	{
		public EventManagementEntityNotFoundException()
		{
			StatusCode = StatusCodes.Status404NotFound;
		}

		public EventManagementEntityNotFoundException(string message) : base(message)
		{
			StatusCode = StatusCodes.Status404NotFound;
		}

		public EventManagementEntityNotFoundException(string message, LogLevel exceptionLevel = LogLevel.Information) : base(message, exceptionLevel)
		{
			StatusCode = StatusCodes.Status404NotFound;
		}

		public EventManagementEntityNotFoundException(string message, Exception inner) : base(message, inner)
		{
			StatusCode = StatusCodes.Status404NotFound;
		}

		public EventManagementEntityNotFoundException(string message, int statusCode = 404) : base(message, statusCode)
		{
		}

		public EventManagementEntityNotFoundException(string message, int statusCode = 404, LogLevel exceptionLevel = LogLevel.Information) : base(message, statusCode, exceptionLevel)
		{
		}
	}
}
