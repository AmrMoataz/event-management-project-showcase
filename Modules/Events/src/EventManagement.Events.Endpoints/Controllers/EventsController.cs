using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Events.Commands;
using EventManagement.Events.Application.Features.Events.Queries;
using EventManagement.Events.Endpoints.Contracts.Events;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Events.Endpoints.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class EventsController(ICQRS cqrs) : ControllerBase
	{
		private readonly ICQRS _cqrs = cqrs ?? throw new ArgumentNullException(nameof(cqrs));

		[HttpGet]
		public async Task<IActionResult> GetEventsAsync()
		{
			var query = new GetEventsQuery();
			return Ok(await _cqrs.Send(query));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetEventAsync([FromRoute] Guid id)
		{
			var query = new GetEventByIdQuery(new Domain.ValueObjects.EventId(id));
			return Ok(await _cqrs.Send(query));
		}

		[HttpPost]
		public async Task<IActionResult> CreateEventAsync([FromBody] CreateEventContract contract)
		{
			var command = new CreateEventCommand(
				contract.Name,
				contract.Description,
				contract.StartDate,
				contract.EndDate,
				new Domain.ValueObjects.OrganizationId(contract.OrganizationId),
				contract.street,
				contract.city,
				contract.country);

			await _cqrs.Send(command);
			return Ok();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteEventAsync([FromRoute] Guid id)
		{
			var command = new DeleteEventCommand(new Domain.ValueObjects.EventId(id));
			await _cqrs.Send(command);
			return NoContent();
		}

		[HttpGet("organization/{organizationId}")]
		public async Task<IActionResult> GetEventsByOrganizationAsync([FromRoute] Guid organizationId)
		{
			var query = new GetEventsByOrganizationIdQuery(new Domain.ValueObjects.OrganizationId(organizationId));
			return Ok(await _cqrs.Send(query));
		}
	}
}
