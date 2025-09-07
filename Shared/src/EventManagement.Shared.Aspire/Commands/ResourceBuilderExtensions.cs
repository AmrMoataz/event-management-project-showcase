using EventManagement.Shared.Aspire.Commands;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Diagnostics;

namespace EventManagement.Shared.Aspire.Commands;

public static class ResourceBuilderExtensions
{
	public static IResourceBuilder<T> WithSwaggerUI<T>(this IResourceBuilder<T> builder)
		where T : IResourceWithEndpoints
	{
		return builder.WithOpenApiDocs("swagger-ui-docs", "Swagger API Documentation", "swagger");
	}

	public static IResourceBuilder<T> WithScalar<T>(this IResourceBuilder<T> builder)
		where T : IResourceWithEndpoints
	{
		return builder.WithOpenApiDocs("scalar-docs", "Scalar API Documentation", "scalar/v1");
	}

	public static IResourceBuilder<T> WithReDoc<T>(this IResourceBuilder<T> builder)
		where T : IResourceWithEndpoints
	{
		return builder.WithOpenApiDocs("redoc-docs", "ReDoc API Documentation", "api-docs");
	}

	private static IResourceBuilder<T> WithOpenApiDocs<T>(this IResourceBuilder<T> builder,
		string name,
		string displayName,
		string openApiUiPath)
		where T : IResourceWithEndpoints
	{
		return builder.WithCommand(
			name,
			displayName,
			executeCommand: async _ =>
			{
				try
				{
					// Base URL
					var endpoint = builder.GetEndpoint("http");

					var url = $"{endpoint.Url}/{openApiUiPath}";

					Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

					return new ExecuteCommandResult { Success = true };
				}
				catch (Exception e)
				{
					return new ExecuteCommandResult { Success = false, ErrorMessage = e.ToString() };
				}
			},
			commandOptions: new CommandOptions { UpdateState = context => context.ResourceSnapshot.HealthStatus == HealthStatus.Healthy ?
				ResourceCommandState.Enabled : ResourceCommandState.Disabled,
				IconName = "AppsListDetail",
				IconVariant = IconVariant.Filled
			});
	}
}
