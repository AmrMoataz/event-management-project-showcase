namespace EventManagement.Shared.Aspire.Database
{
	public static class DatabaseExtensions
	{
		public static (IResourceBuilder<PostgresServerResource>, IResourceBuilder<PostgresDatabaseResource>) AddPostgresDatabase(this IDistributedApplicationBuilder builder)
		{
			var password = builder.AddParameter("PsglPassword", secret: true);
			var username = builder.AddParameter("PsglUsername", secret: true);

			var postgres = builder.AddPostgres("eventmanagement-shared-postgres", username, password)
			.WithPgAdmin()
			.WithDataVolume("eventmanagement-db-volume", isReadOnly: false)
			.WithLifetime(ContainerLifetime.Persistent)
			.WithContainerName("eventmanagement-shared-postgres");

			var postgresdb = postgres.AddDatabase("eventmanagement-db");

			return (postgres, postgresdb);
		}

		public static (IResourceBuilder<MongoDBServerResource>, IResourceBuilder<MongoDBDatabaseResource>) AddMongoDatabase(this IDistributedApplicationBuilder builder)
		{
			var password = builder.AddParameter("mongoPassword", secret: true);
			var username = builder.AddParameter("mongoUsername", secret: true);

			var mongo = builder.AddMongoDB("eventmanagement-shared-mongo", null, username, password)
				.WithDataVolume("eventmanagement-db-mongo-volume", isReadOnly: false)
				.WithLifetime(ContainerLifetime.Persistent)
				.WithContainerName("eventmanagement-shared-mongo");

			var mongoDB = mongo.AddDatabase("eventmanagement-mongo-db");

			return (mongo, mongoDB);
		}
	}
}
