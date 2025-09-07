using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventManagement.Events.Infrastructure
{
	public class DbContextDesignTimeFactory : IDesignTimeDbContextFactory<EventsDbContext>
	{
		public EventsDbContext CreateDbContext(string[] args)
		{
			var optionsBuilder = new DbContextOptionsBuilder<EventsDbContext>();
			var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

			var configuration = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false)
				.AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Local"}.json", optional: true)
				.Build();

			var connectionString = configuration.GetConnectionString("eventmanagement-db");

			optionsBuilder.UseNpgsql(connectionString);

			return new EventsDbContext(optionsBuilder.Options, new serviceScopeFactoryMock());
		}
	}

	internal class serviceScopeFactoryMock : IServiceScopeFactory
	{
		public IServiceScope CreateScope()
		{
			return null;
		}
	}
}
