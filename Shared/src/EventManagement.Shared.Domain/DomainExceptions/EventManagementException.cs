using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EventManagement.Shared.Domain.DomainExceptions
{
	public abstract class EventManagementException : Exception
	{
		public int? StatusCode { get; protected set; } = StatusCodes.Status400BadRequest;
		public LogLevel ExceptionLevel { get; protected set; } = LogLevel.Information;

		public EventManagementException()
		{
		}

		public EventManagementException(string message) : base(message)
		{
		}

		public EventManagementException(
			string message,
			LogLevel exceptionLevel = LogLevel.Information) : base(message)
		{
			ExceptionLevel = exceptionLevel;
		}

		public EventManagementException(
			string message,
			Exception inner) : base(message, inner)
		{

		}

		public EventManagementException(
			string message,
			int statusCode = StatusCodes.Status400BadRequest) : this(message)
		{
			StatusCode = statusCode;
		}

		public EventManagementException(
			string message,
			int statusCode = StatusCodes.Status400BadRequest,
			LogLevel exceptionLevel = LogLevel.Information) : this(message)
		{
			StatusCode = statusCode;
			ExceptionLevel = exceptionLevel;
		}
	}
}
