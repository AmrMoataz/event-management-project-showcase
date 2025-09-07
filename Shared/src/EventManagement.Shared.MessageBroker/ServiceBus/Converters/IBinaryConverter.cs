namespace EventManagement.Shared.MessageBroker.ServiceBus.Converters
{
	public interface IBinaryConverter
	{
		T BinaryToObject<T>(byte[] bytes);
		byte[] ObjectToBinary<T>(T obj);
	}
}