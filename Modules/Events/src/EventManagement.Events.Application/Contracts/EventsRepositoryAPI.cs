using EventManagement.Contracts.Events.Interfaces;
using EventManagement.Contracts.Events.Messages.Queries;
using EventManagement.Events.Application.Repository;

namespace EventManagement.Events.Application.Contracts
{
	public class EventsRepositoryAPI(IEventUnitOfWork unitOfWork) : IEventAPI
	{
		private readonly IEventUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

		public async Task<GetEventForBookingResponse> GetEventForBookingAsync(GetEventForBookingQuery query)
		{
			var @event = await _unitOfWork.EventRepository.GetByIdAsync(new Domain.ValueObjects.EventId(query.EventId));

			return new GetEventForBookingResponse(@event.Id.Value, @event.Name);
		}
	}
}
