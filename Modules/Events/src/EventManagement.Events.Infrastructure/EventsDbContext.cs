using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Domain.Entities;
using EventManagement.Shared.Domain;
using EventManagement.Shared.Domain.EmbeddedEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Reflection;

namespace EventManagement.Events.Infrastructure
{
	public class EventsDbContext(DbContextOptions<EventsDbContext> options,
		IServiceScopeFactory serviceScopeFactory) : DbContext(options)
	{
		private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException(nameof(serviceScopeFactory));

		public DbSet<Organization> organizations => Set<Organization>();
		public DbSet<Event> Events => Set<Event>();

		public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
		{
			var domainEvents = ChangeTracker.Entries<EntityBase>()
				.Select(e => e.Entity)
				.Where(e => e.GetDomainEvents() != null && e.GetDomainEvents().Any())
				.SelectMany(x => x.GetDomainEvents()).ToList();

			//_logger.LogInformation("Domain events to fire {@DomainEvents}/{DomainEventCount}", domainEvents, domainEvents.Count);

			var result = await base.SaveChangesAsync(cancellationToken);
			await PublishDomainEventsAsync(domainEvents);

			return result;
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
			modelBuilder.HasDefaultSchema("event");

			// Ensure DateTimeOffset values are stored in UTC (offset 0) for PostgreSQL timestamptz
			// Npgsql only supports DateTimeOffset with offset 0 when mapped to 'timestamp with time zone'.
			// We convert CLR DateTimeOffset -> provider DateTime (UTC) when saving, and back on read.
			var dtoToUtcDateTime = new ValueConverter<DateTimeOffset, DateTime>(
				v => v.UtcDateTime,
				v => new DateTimeOffset(DateTime.SpecifyKind(v, DateTimeKind.Utc))
			);

			var nullableDtoToUtcDateTime = new ValueConverter<DateTimeOffset?, DateTime?>(
				v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
				v => v.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)) : (DateTimeOffset?)null
			);

			foreach (var entityType in modelBuilder.Model.GetEntityTypes())
			{
				foreach (var property in entityType.GetProperties())
				{
					if (property.ClrType == typeof(DateTimeOffset))
					{
						property.SetValueConverter(dtoToUtcDateTime);
					}
					else if (property.ClrType == typeof(DateTimeOffset?))
					{
						property.SetValueConverter(nullableDtoToUtcDateTime);
					}
				}
			}
			base.OnModelCreating(modelBuilder);
		}

		private async Task PublishDomainEventsAsync(IEnumerable<DomainEvent> domainEvents)
		{
			foreach (var entity in ChangeTracker.Entries<EntityBase>().Select(e => e.Entity))
			{
				entity.ClearDomainEvents();
			}

			using (var scope = _serviceScopeFactory.CreateScope())
			{
				var publisher = scope.ServiceProvider.GetRequiredService<ICQRS>();

				foreach (var domainEvent in domainEvents)
				{
					await publisher.Publish(domainEvent);
				}
			}
		}
	}
}
