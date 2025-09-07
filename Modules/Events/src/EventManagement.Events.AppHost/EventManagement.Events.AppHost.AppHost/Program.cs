using EventManagement.Shared.Aspire.Commands;
using EventManagement.Shared.Aspire.Database;
using EventManagement.Shared.Aspire.Servicebus;
using EventManagement.Shared.Aspire.Storage;

var builder = DistributedApplication.CreateBuilder(args);

var (postgres, postgresdb) = builder.AddPostgresDatabase();


var api = builder.AddProject<Projects.EventManagement_API>("event-management-api")
	.WaitFor(postgres)
	.WaitFor(postgresdb)
	.WithReference(postgresdb);

api
	.WithSwaggerUI()
	.WithReDoc()
	.WithScalar();


if (builder.Environment.EnvironmentName == "Local")
{
	var serviceBusEmulator = builder.AddServiceBusEmulator();
	var storage = builder.AddAzureStorageEmulator();

	api.WaitFor(storage)
	.WithReference(storage);

	api.WaitFor(serviceBusEmulator)
		.WithReference(serviceBusEmulator);
}

builder.Build().Run();
