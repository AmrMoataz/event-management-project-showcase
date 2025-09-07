using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EventManagement.Shared.Domain.DomainExceptions
{
	public class EventManagementBadRequestException : EventManagementException
	{
		public EventManagementBadRequestException()
		{
			StatusCode = StatusCodes.Status400BadRequest;
		}

		public EventManagementBadRequestException(string message) : base(message)
		{
			StatusCode = StatusCodes.Status400BadRequest;
		}

		public EventManagementBadRequestException(string message, LogLevel exceptionLevel = LogLevel.Information) : base(message, exceptionLevel)
		{
			StatusCode = StatusCodes.Status400BadRequest;
		}

		public EventManagementBadRequestException(string message, Exception inner) : base(message, inner)
		{
			StatusCode = StatusCodes.Status400BadRequest;
		}

		public EventManagementBadRequestException(string message, int statusCode = 400) : base(message, statusCode)
		{
		}

		public EventManagementBadRequestException(string message, int statusCode = 400, LogLevel exceptionLevel = LogLevel.Information) : base(message, statusCode, exceptionLevel)
		{
		}
	}
}
