namespace EventManagement.Bookings.Domain.ValueObjects
{
	public record Ticket(string Id, string Type, string Description, Money Price, int Quantity);
}
