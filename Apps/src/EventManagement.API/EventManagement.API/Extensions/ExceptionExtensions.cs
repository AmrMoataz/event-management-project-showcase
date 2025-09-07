using EventManagement.Shared.Domain.DomainExceptions;

namespace EventManagement.API.Extensions
{
	public static class ExceptionExtensions
	{
		public static int GetErrorCode(this Exception exception)
		{
			if (exception is EventManagementException Exception && Exception.StatusCode.HasValue)
			{
				return Exception.StatusCode.Value;
			}

			return exception switch
			{
				ArgumentNullException
				or ArgumentException
				or NotSupportedException
				or FormatException => StatusCodes.Status400BadRequest,
				NotImplementedException => StatusCodes.Status501NotImplemented,
				UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
				AccessViolationException => StatusCodes.Status403Forbidden,
				NullReferenceException
				or _ => StatusCodes.Status500InternalServerError,
			};
		}
	}
}
