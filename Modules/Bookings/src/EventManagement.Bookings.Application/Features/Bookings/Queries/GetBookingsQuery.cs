using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Application.Features.Bookings.DTOs;
using EventManagement.Bookings.Application.Repository;
using Microsoft.Extensions.Logging;

namespace EventManagement.Bookings.Application.Features.Bookings.Queries
{
	public sealed record GetBookingsQuery : ICommand<IReadOnlyCollection<BookingDTO>>;

	public class GetBookingsQueryHandler(
		ILogger<GetBookingsQuery> logger,
		IBookingUnitOfWork unitOfWork) : ICommandHandler<GetBookingsQuery, IReadOnlyCollection<BookingDTO>>
	{
		private readonly IBookingUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
		private readonly ILogger<GetBookingsQuery> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public async Task<IReadOnlyCollection<BookingDTO>> Handle(GetBookingsQuery command, CancellationToken cancellationToken)
		{
			var bookings = await _unitOfWork.BookingRepository.GetAllAsync(cancellationToken);

			_logger.LogInformation("Found {Count} booking", bookings.Count());

			return bookings
				.Select(b => new BookingDTO(
					b.Id.Value,
					b.EventTitle,
					b.Customer,
					b.TotalPrice,
					b.Status,
					b.BookingDate))
				.ToList()
				.AsReadOnly();
		}
	}
}
