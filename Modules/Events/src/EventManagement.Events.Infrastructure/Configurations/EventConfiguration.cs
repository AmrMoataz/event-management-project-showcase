using EventManagement.Events.Domain.Entities;
using EventManagement.Events.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Events.Infrastructure.Configurations
{
	public class EventConfiguration : IEntityTypeConfiguration<Event>
	{
		public void Configure(EntityTypeBuilder<Event> builder)
		{
			builder.HasKey(x => x.Id);

			builder.Property(p => p.Id)
			.HasConversion(
				id => id.Value,
				value => new EventId(value));

			builder.OwnsOne(e => e.Address);

			builder.HasOne(e => e.Organization)
				.WithMany(o => o.Events)
				.HasForeignKey(e => e.OrganizationId)
				.OnDelete(DeleteBehavior.NoAction);
		}
	}
}
