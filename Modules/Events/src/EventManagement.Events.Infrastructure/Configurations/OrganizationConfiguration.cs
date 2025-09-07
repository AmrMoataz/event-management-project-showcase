using EventManagement.Events.Domain.Entities;
using EventManagement.Events.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Events.Infrastructure.Configurations
{
	public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
	{
		public void Configure(EntityTypeBuilder<Organization> builder)
		{
			builder.HasKey(o => o.Id);

			builder.Property(p => p.Id)
			.HasConversion(
				id => id.Value,
				value => new OrganizationId(value));
		}
	}
}
