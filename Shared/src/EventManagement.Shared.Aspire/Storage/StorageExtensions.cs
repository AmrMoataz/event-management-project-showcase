using Aspire.Hosting.Azure;

namespace EventManagement.Shared.Aspire.Storage
{
	public static class StorageExtensions
	{
		public static IResourceBuilder<AzureBlobStorageResource> AddAzureStorageEmulator(this IDistributedApplicationBuilder builder)
		{
			return builder.AddAzureStorage("storage").RunAsEmulator(
						 azurite =>
						 {
							 azurite.WithBlobPort(27000)
									.WithQueuePort(27001)
									.WithTablePort(27002);
							 azurite.WithDataVolume();
							 azurite.WithLifetime(ContainerLifetime.Persistent);

						 }).AddBlobs("blobs");
		}
	}
}
