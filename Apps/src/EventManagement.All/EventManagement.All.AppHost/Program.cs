using EventManagement.Shared.Aspire.Commands;
using EventManagement.Shared.Aspire.Database;
using EventManagement.Shared.Aspire.Servicebus;
using EventManagement.Shared.Aspire.Storage;

var builder = DistributedApplication.CreateBuilder(args);

var (mongo, mongoDB) = builder.AddMongoDatabase();
var (postgres, postgresdb) = builder.AddPostgresDatabase();


var api = builder.AddProject<Projects.EventManagement_API>("event-management-api")
	.WaitFor(mongo)
	.WaitFor(mongoDB)
	.WithReference(mongoDB)
	.WaitFor(postgres)
	.WaitFor(postgresdb)
	.WithReference(postgresdb);

api
	.WithSwaggerUI()
	.WithReDoc()
	.WithScalar();

//// Add Angular frontend as an NPM app (served on http://localhost:4200)
//var client = builder
//	.AddNpmApp("event-management-client", "..\\EventManagement.Client\\event-management")
//	.WithReference(api)
//	.WaitFor(api)
//	.WithHttpEndpoint(env: "PORT")
//	.WithExternalHttpEndpoints()
//	.PublishAsDockerFile();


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
