using EventManagement.API.Extensions;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Internal;

namespace EventManagement.API.ExceptionHandlers
{
	public class ExceptionLoggingHandler(ISystemClock _systemClock, ILogger<ExceptionLoggingHandler> _logger) : IExceptionHandler
	{
		public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
		{
			var statusCode = exception.GetErrorCode();

			using var scope = _logger.BeginScope("{Path}/{Exception}/{StatusCode}", httpContext.Request.Path.Value, exception.GetType().Name, statusCode);

			var logLevel = GetExceptionLevel(exception);
			_logger.Log(logLevel, "{ExceptionError}/{StackTrace}", exception.Message, exception.StackTrace);

			return ValueTask.FromResult(false);
		}

		private LogLevel GetExceptionLevel(Exception exception)
		{
			if (exception is EventManagementException luftbornException)
			{
				return luftbornException.ExceptionLevel;
			}

			return LogLevel.Error;
		}
	}
}
