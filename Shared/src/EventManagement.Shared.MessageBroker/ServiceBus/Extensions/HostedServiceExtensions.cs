using Microsoft.Extensions.DependencyInjection;
using EventManagement.Shared.MessageBroker.ServiceBus.Configuration;
using EventManagement.Shared.MessageBroker.ServiceBus.ServiceHandler;

namespace EventManagement.Shared.MessageBroker.ServiceBus.Extensions
{
	public static class HostedServiceExtensions
	{
		public static IServiceCollection SetupTopicHostedService<T>(this IServiceCollection services, Action<TopicHostedServiceConfiguration<T>> options) where T : TopicHostedServiceBase<T>
		{
			if (options == null)
			{
				throw new ArgumentNullException(nameof(options), @"Please provide topic hosted service Configurations.");
			}
			var config = new TopicHostedServiceConfiguration<T>();
			options.Invoke(config);
			if (string.IsNullOrWhiteSpace(config.ServiceName))
			{
				throw new ArgumentNullException(nameof(TopicHostedServiceConfiguration<T>.ServiceName), @"Service name (Topic) must be provided.");
			}

			services.AddSingleton(config);
			services.AddHostedService<T>();
			return services;
		}

		public static IServiceCollection SetupQueueHostedService<T>(this IServiceCollection services, Action<QueueHostedServiceConfiguration<T>> options) where T : QueueHostedServiceBase<T>
		{
			if (options == null)
			{
				throw new ArgumentNullException(nameof(options), @"Please provide queue hosted service Configurations.");
			}
			var config = new QueueHostedServiceConfiguration<T>();
			options.Invoke(config);
			if (string.IsNullOrWhiteSpace(config.ServiceName))
			{
				throw new ArgumentNullException(nameof(QueueHostedServiceConfiguration<T>.ServiceName), @"Service name (Queue) must be provided.");
			}

			services.AddSingleton(config);
			services.AddHostedService<T>();
			return services;
		}
	}
}
