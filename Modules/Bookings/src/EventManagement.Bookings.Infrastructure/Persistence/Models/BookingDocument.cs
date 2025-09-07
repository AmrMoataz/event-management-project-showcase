using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EventManagement.Bookings.Infrastructure.Persistence.Models
{
	public class BookingDocument
	{
		[BsonId]
		[BsonRepresentation(BsonType.String)]
		public Guid Id { get; set; }

		[BsonElement("eventId")]
		[BsonRepresentation(BsonType.String)]
		public Guid EventId { get; set; }

		[BsonElement("eventTitle")]
		public string EventTitle { get; set; }

		[BsonElement("customerId")]
		public string CustomerId { get; set; }

		[BsonElement("customer")]
		public CustomerDocument Customer { get; set; }

		[BsonElement("tickets")]
		public List<TicketDocument> Tickets { get; set; } = new();

		[BsonElement("totalPrice")]
		public MoneyDocument TotalPrice { get; set; }

		[BsonElement("status")]
		public string Status { get; set; }

		[BsonElement("bookingDate")]
		public DateTimeOffset BookingDate { get; set; }

		[BsonElement("cancellationReason")]
		public string? CancellationReason { get; set; }
	}

	public class CustomerDocument
	{
		[BsonElement("id")]
		public string Id { get; set; }

		[BsonElement("name")]
		public string Name { get; set; }

		[BsonElement("email")]
		public string Email { get; set; }

		[BsonElement("phone")]
		public string? Phone { get; set; }
	}

	public class TicketDocument
	{
		[BsonElement("id")]
		public string Id { get; set; }

		[BsonElement("type")]
		public string Type { get; set; }

		[BsonElement("description")]
		public string Description { get; set; }

		[BsonElement("price")]
		public MoneyDocument Price { get; set; }

		[BsonElement("quantity")]
		public int Quantity { get; set; }
	}

	public class MoneyDocument
	{
		[BsonElement("amount")]
		public decimal Amount { get; set; }

		[BsonElement("currency")]
		public string Currency { get; set; }
	}
}
