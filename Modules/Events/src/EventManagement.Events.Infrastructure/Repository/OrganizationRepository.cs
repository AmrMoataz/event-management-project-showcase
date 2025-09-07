using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.Entities;
using EventManagement.Events.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Events.Infrastructure.Repository
{
	public class OrganizationRepository(EventsDbContext context) : IOrganizationRepository
	{
		private readonly EventsDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
		private readonly DbSet<Organization> _organizationSet = context.Set<Organization>();

		public void Add(Organization newOrganization)
		{
			_organizationSet.Add(newOrganization);
		}

		public async Task<bool> ExistsAsync(OrganizationId organizationId)
		{
			return await _organizationSet.AnyAsync(o => o.Id == organizationId);
		}

		public async Task<IReadOnlyCollection<Organization>> GetAllAsync()
		{
			var organizations = await _organizationSet
				.AsNoTracking()
				.ToListAsync();

			return organizations.AsReadOnly();
		}

		public async Task<Organization> GetByIdAsync(OrganizationId organizationId)
		{
			var organization = await _organizationSet
				.AsNoTracking()
				.SingleOrDefaultAsync(o => o.Id == organizationId);

			return organization;
		}

		public void Remove(Organization organization)
		{
			_organizationSet.Remove(organization);
		}

		public void Update(Organization organization)
		{
			_organizationSet.Update(organization);
		}
	}
}
