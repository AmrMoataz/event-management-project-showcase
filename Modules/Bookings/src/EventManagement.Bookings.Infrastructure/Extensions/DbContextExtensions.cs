using EventManagement.Bookings.Application.Repository;
using EventManagement.Bookings.Infrastructure.Persistence;
using EventManagement.Bookings.Infrastructure.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace EventManagement.Bookings.Infrastructure.Extensions
{
	public static class DbContextExtensions
	{
		public static IHostApplicationBuilder AddBookingsDbContext(
			this IHostApplicationBuilder builder)
		{
			var connectionString = builder.Configuration.GetConnectionString("eventmanagement-mongo-db") ?? throw new ArgumentNullException("Connection string not found");

			builder.AddMongoDBClient("eventmanagement-mongo-db");

			builder.Services.AddSingleton(sp =>
			{
				var logger = sp.GetRequiredService<ILogger<BookingDbContext>>();
				var serviceFactory = sp.GetRequiredService<IServiceScopeFactory>();
				var mongoClient = sp.GetRequiredService<IMongoClient>();

				return new BookingDbContext(logger, serviceFactory, mongoClient);
			});

			builder.Services.AddScoped<IBookingRepository, BookingRepository>();
			builder.Services.AddScoped<IBookingUnitOfWork, BookingUnitOfWork>();

			return builder;
		}
	}
}
