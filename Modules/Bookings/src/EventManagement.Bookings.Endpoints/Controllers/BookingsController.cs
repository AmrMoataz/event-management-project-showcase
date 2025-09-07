using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Application.Features.Bookings.Commands;
using EventManagement.Bookings.Application.Features.Bookings.Queries;
using EventManagement.Bookings.Endpoints.Contracts.Bookings;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Bookings.Endpoints.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class BookingsController : ControllerBase
	{
		private readonly ICQRS _cqrs;

		public BookingsController(ICQRS cqrs)
		{
			_cqrs = cqrs ?? throw new ArgumentNullException(nameof(cqrs));
		}

		[HttpGet]
		public async Task<IActionResult> GetBookingsAsync()
		{
			var query = new GetBookingsQuery();
			return Ok(await _cqrs.Send(query));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetBookingAsync([FromRoute] Guid id)
		{
			var query = new GetBookingByIdQuery(new Domain.ValueObjects.BookingId(id));
			return Ok(await _cqrs.Send(query));
		}

		[HttpGet("event/{eventId}")]
		public async Task<IActionResult> GetBookingsByEventAsync([FromRoute] Guid eventId)
		{
			var query = new GetBookingsByEventIdQuery(eventId);
			return Ok(await _cqrs.Send(query));
		}

		[HttpPost]
		public async Task<IActionResult> CreateBookingAsync([FromBody] CreateBookingContract contract)
		{
			var command = new CreateBookingCommand(
				contract.EventId,
				contract.CustomerId,
				contract.CustomerName,
				contract.CustomerEmail,
				contract.CustomerPhone);

			await _cqrs.Send(command);
			return Ok();
		}

		[HttpPost("{id}/cancel")]
		public async Task<IActionResult> CancelBookingAsync([FromRoute] Guid id, [FromBody] string cancellationReason)
		{
			var command = new CancelBookingCommand(new Domain.ValueObjects.BookingId(id), cancellationReason);
			await _cqrs.Send(command);
			return NoContent();
		}

		[HttpPost("{id}/tickets")]
		public async Task<IActionResult> AddBookingTicketAsync([FromRoute] Guid id, [FromBody] AddBookingTicketContract contract)
		{
			var command = new AddBookingTicketCommand(
				new Domain.ValueObjects.BookingId(id),
				contract.Quantity,
				contract.TicketType,
				contract.Description,
				contract.Price);

			await _cqrs.Send(command);
			return NoContent();
		}
	}
} 
