using Elnajjar.CQRS.Extensions;
using EventManagement.API.ExceptionHandlers;
using EventManagement.Bookings.Infrastructure.Extensions;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Infrastructure.Extensions;
using EventManagement.Shared.Logging;
using EventManagement.Shared.MessageBroker.ServiceBus.Extensions;
using Microsoft.Extensions.Internal;
using Scalar.AspNetCore;
using Serilog;
using EventManagement.Shared.ServiceDefaults;
using EventManagement.Contracts.Events.Interfaces;
using EventManagement.Events.Application.Contracts;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = LoggerConfigurations.CreateSerilogLogger("EventManagement.API");

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();

builder.AddEventDbContext();
builder.AddBookingsDbContext();

builder.Services.AddServiceBus(builder.Configuration);

builder.Services.AddExceptionHandler<ExceptionLoggingHandler>();
builder.Services.AddExceptionHandler<ExceptionResponseHandler>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<ISystemClock, SystemClock>();
builder.Services.AddScoped<IEventAPI, EventsRepositoryAPI>();

var applicationAssemblies = AppDomain.CurrentDomain
					.GetAssemblies().Where(x => x.GetName().Name.Contains("Application")).ToList();

builder.Services.AddCQRS(applicationAssemblies.ToArray());
builder.Services.AddLoggingCQRSDecorator();


builder.Services.AddCors(options =>
{
	options.AddPolicy(name: "CORS_Policy", builder =>
	{
		builder
			.AllowAnyOrigin()
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
	options.SwaggerEndpoint("/openapi/v1.json", "Event Management API v1");
});

app.UseReDoc(options =>
{
	options.SpecUrl("/openapi/v1.json");
});

app.MapScalarApiReference();

var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
var scope = scopeFactory.CreateScope();

var eventUnitOfWork = scope.ServiceProvider.GetRequiredService<IEventUnitOfWork>();
eventUnitOfWork.Migrate();

app.UseExceptionHandler();

app.UseCors("CORS_Policy");
app.UseHttpsRedirection();

app.MapControllers();
app.Map("/", async context => { await context.Response.WriteAsync("Welcome to Event Management API."); });
app.Map("/status", async context => { await context.Response.WriteAsync("Welcome to Event Management API."); });

app.Run();

