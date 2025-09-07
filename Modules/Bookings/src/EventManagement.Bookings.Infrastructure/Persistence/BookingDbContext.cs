using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Domain.Entities;
using EventManagement.Bookings.Infrastructure.Persistence.Models;
using EventManagement.Shared.Domain.EmbeddedEntities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System.Collections.Concurrent;

namespace EventManagement.Bookings.Infrastructure.Persistence
{
	public class BookingDbContext
	{
		private readonly IMongoDatabase _database;
		private readonly ILogger<BookingDbContext> _logger;
		private readonly IServiceScopeFactory _serviceScopeFactory;
		private readonly ConcurrentQueue<DomainEvent> _domainEvents = new();

		public BookingDbContext(
			ILogger<BookingDbContext> logger,
			IServiceScopeFactory serviceScopeFactory,
			IMongoClient mongoClient)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_serviceScopeFactory = serviceScopeFactory;
			_database = mongoClient.GetDatabase("eventmanagement-mongo-db");

			// Ensure indexes are created
			CreateIndexes();
		}

		public IMongoCollection<BookingDocument> Bookings => _database.GetCollection<BookingDocument>("bookings");

		private void CreateIndexes()
		{
			try
			{
				// Create index on EventId for faster lookups
				var eventIdIndex = Builders<BookingDocument>.IndexKeys.Ascending(b => b.EventId);
				var eventIdIndexOptions = new CreateIndexOptions { Name = "IX_Bookings_EventId" };
				Bookings.Indexes.CreateOne(new CreateIndexModel<BookingDocument>(eventIdIndex, eventIdIndexOptions));

				// Create index on CustomerId for faster lookups
				var customerIdIndex = Builders<BookingDocument>.IndexKeys.Ascending(b => b.CustomerId);
				var customerIdIndexOptions = new CreateIndexOptions { Name = "IX_Bookings_CustomerId" };
				Bookings.Indexes.CreateOne(new CreateIndexModel<BookingDocument>(customerIdIndex, customerIdIndexOptions));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating MongoDB indexes");
				throw;
			}
		}

		public async Task<bool> SaveChangesAsync(Booking booking, CancellationToken cancellationToken = default)
		{
			if (booking == null) throw new ArgumentNullException(nameof(booking));

			// Collect domain events before saving
			if (booking.GetDomainEvents() is { Count: > 0 } domainEvents)
			{
				foreach (var domainEvent in domainEvents)
				{
					_domainEvents.Enqueue(domainEvent);
				}
				booking.ClearDomainEvents();
			}

			// Publish domain events
			await PublishDomainEventsAsync(cancellationToken);

			return true;
		}

		private async Task PublishDomainEventsAsync(CancellationToken cancellationToken)
		{
			if (_serviceScopeFactory == null) return;

			using var scope = _serviceScopeFactory.CreateScope();
			var publisher = scope.ServiceProvider.GetRequiredService<ICQRS>();

			while (_domainEvents.TryDequeue(out var domainEvent))
			{
				await publisher.Publish(domainEvent, cancellationToken);
			}
		}
	}

	public class MongoDbSettings
	{
		public string ConnectionString { get; set; }
		public string DatabaseName { get; set; }
	}
}
