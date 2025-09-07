namespace EventManagement.Events.Domain.ValueObjects
{
	public sealed record EventAddress
	{
		public required string Street { get; init; }
		public required string City { get; init; }
		public required string Country { get; init; }
	}
}
