using EventManagement.API.Extensions;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Internal;
using EventManagement.API.Responses;

namespace EventManagement.API.ExceptionHandlers
{
	public class ExceptionResponseHandler(ISystemClock _systemClock) : IExceptionHandler
	{
		public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
		{
			var options = new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase
			};

			var statusCode = exception.GetErrorCode();

			var responseString = JsonSerializer.Serialize(new ErrorResponse(
				_systemClock.UtcNow.DateTime,
				statusCode,
				exception.GetType().Name,
				exception.Message,
				httpContext.Request.Path.Value), options);

			httpContext.Response.StatusCode = statusCode;
			var reponseAsBytes = Encoding.UTF8.GetBytes(responseString);
			httpContext.Response.Body.WriteAsync(reponseAsBytes);

			return ValueTask.FromResult(true);
		}
	}
}
