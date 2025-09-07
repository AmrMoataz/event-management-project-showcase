using EventManagement.Bookings.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EventManagement.Bookings.Application.Repository
{
	public interface IBookingRepository
	{
		Task<Booking> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
		Task<IEnumerable<Booking>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default);
		Task<IEnumerable<Booking>> GetAllAsync(CancellationToken cancellationToken = default);
		Task AddAsync(Booking booking, CancellationToken cancellationToken = default);
		Task Update(Booking booking, CancellationToken cancellationToken = default);
		Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
	}
}
