using EventManagement.Shared.Aspire.Commands;
using EventManagement.Shared.Aspire.Database;

var builder = DistributedApplication.CreateBuilder(args);

var (mongo, mongoDB) = builder.AddMongoDatabase();


var api = builder.AddProject<Projects.EventManagement_API>("event-management-api")
	.WaitFor(mongo)
	.WaitFor(mongoDB)
	.WithReference(mongoDB);

api
	.WithSwaggerUI()
	.WithReDoc()
	.WithScalar();

builder.Build().Run();
