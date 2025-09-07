namespace EventManagement.Bookings.Endpoints.Contracts.Bookings
{
	public sealed record AddBookingTicketContract(int Quantity, string TicketType, string Description, decimal Price);
}
