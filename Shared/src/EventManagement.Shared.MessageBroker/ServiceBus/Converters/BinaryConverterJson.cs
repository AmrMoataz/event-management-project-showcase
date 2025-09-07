using System.Text;
using Newtonsoft.Json;

namespace EventManagement.Shared.MessageBroker.ServiceBus.Converters
{
	public class BinaryConverterJson : IBinaryConverter
	{
		public byte[] ObjectToBinary<T>(T obj)
		{
			var jsonString = JsonConvert.SerializeObject(obj);
			var bytes = Encoding.UTF8.GetBytes(jsonString);
			return bytes;
		}

		public T BinaryToObject<T>(byte[] bytes)
		{
			var jsonString = Encoding.UTF8.GetString(bytes);
			var obj = JsonConvert.DeserializeObject<T>(jsonString);
			return obj;
		}
	}
}