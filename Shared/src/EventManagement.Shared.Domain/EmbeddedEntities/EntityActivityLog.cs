namespace EventManagement.Shared.Domain.EmbeddedEntities
{
	public record EntityActivityLog(string Log, Guid CreatedById, DateTimeOffset CreatedAt);
}
