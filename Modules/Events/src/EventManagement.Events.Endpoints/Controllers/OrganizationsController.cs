using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Oragnizations.Commands;
using EventManagement.Events.Application.Features.Oragnizations.Queries;
using EventManagement.Events.Endpoints.Contracts.Organizations;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Events.Endpoints.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class OrganizationsController(ICQRS cqrs) : ControllerBase
	{
		private readonly ICQRS _cqrs = cqrs ?? throw new ArgumentNullException(nameof(cqrs));

		[HttpGet]
		public async Task<IActionResult> GetOrganizationsAsync()
		{
			var query = new GetOrganizationsQuery();
			return Ok(await _cqrs.Send(query));
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetOrganizationAsync([FromRoute] Guid id)
		{
			var query = new GetOrganizationByIdQuery(new Domain.ValueObjects.OrganizationId(id));
			return Ok(await _cqrs.Send(query));
		}

		[HttpPost]
		public async Task<IActionResult> CreateOrganizationAsync([FromBody] CreateOrganizationContract contract)
		{
			var command = new CreateOrganizationCommand(contract.Name);
			await _cqrs.Send(command);
			return Ok();
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateOrganizationAsync([FromRoute] Guid id, UpdateOrganizationContract contract)
		{
			var command = new UpdateOrganizationCommand(new Domain.ValueObjects.OrganizationId(id), contract.Name);
			await _cqrs.Send(command);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteOrganizationAsync([FromRoute] Guid id)
		{
			var command = new DeleteOrganizationCommand(new Domain.ValueObjects.OrganizationId(id));
			await _cqrs.Send(command);
			return NoContent();
		}
	}
}
