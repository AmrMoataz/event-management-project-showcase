using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore.Migrations;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Infrastructure.Repository;

namespace EventManagement.Events.Infrastructure.Extensions
{
	public static class DbContextExtensions
	{
		public static IHostApplicationBuilder AddEventDbContext(this IHostApplicationBuilder builder)
		{
			var connectionString = builder.Configuration.GetConnectionString("eventmanagement-db") ?? throw new ArgumentNullException("Connection string not found");
			var migrationsAssembly = typeof(EventsDbContext).Assembly.GetName().Name!;

			var environment = builder.Environment.EnvironmentName ?? throw new ArgumentNullException("Aspnet environment not found");

			builder.Services.AddDbContext<EventsDbContext>(options =>
			{
				options.UseNpgsql(
				connectionString,
				o =>
				{
					o.MigrationsHistoryTable(
					tableName: $"{HistoryRepository.DefaultTableName}_Event",
					schema: "event");
					o.MigrationsAssembly(migrationsAssembly);
				});

				if (environment.Equals("Local") || environment.Equals("Development"))
				{
					options.EnableSensitiveDataLogging();
					options.EnableDetailedErrors();
				}
			});

			builder.Services.AddScoped<IEventUnitOfWork, EventUnitOfWork>();
			return builder;
		}
	}
}
