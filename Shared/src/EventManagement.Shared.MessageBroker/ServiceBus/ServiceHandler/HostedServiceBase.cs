using System.Diagnostics;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EventManagement.Shared.MessageBroker.ServiceBus.Configuration;
using EventManagement.Shared.MessageBroker.ServiceBus.Enums;

namespace EventManagement.Shared.MessageBroker.ServiceBus.ServiceHandler
{
	public abstract class HostedServiceBase<T> : IHostedService
	{
		protected readonly ILogger<HostedServiceBase<T>> _logger;
		protected const string logTemplate = "{@step} {@serviceName}";
		protected readonly string _serviceName;
		protected readonly int _maxConcurrentCalls;
		protected ServiceBusProcessor serviceBusProcessor;

		protected HostedServiceBase(ILogger<HostedServiceBase<T>> logger, IHostedServiceConfiguration<T> hostedServiceConfiguration)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			_serviceName = hostedServiceConfiguration.ServiceName;
			_maxConcurrentCalls = hostedServiceConfiguration.MaxConcurrentCalls;
		}


		public Task StartAsync(CancellationToken cancellationToken)
		{
			using (_logger.BeginScope("ServiceName: {serviceName}", _serviceName))
			{
				return Task.Run(() =>
				{
					_logger.LogInformation($"{logTemplate} Starting hosted service...", JobExecutionStep.Starting, _serviceName);
					serviceBusProcessor = CreateServiceBusProcessorAsync().GetAwaiter().GetResult();
					serviceBusProcessor.ProcessMessageAsync += ProcessMessagesAsync;
					serviceBusProcessor.ProcessErrorAsync += MessageFailedAsync;
					serviceBusProcessor.StartProcessingAsync(cancellationToken);
				}, cancellationToken);
			}
		}

		public async Task StopAsync(CancellationToken cancellationToken)
		{
			_logger.LogInformation($"{logTemplate} hosted service...", JobExecutionStep.Stopping, _serviceName);
			await serviceBusProcessor.CloseAsync().ConfigureAwait(false);
		}

		public virtual void Dispose()
		{
			_logger.LogInformation($"{logTemplate} {{@type}} Disposing hosted service...", HostedServiceStep.Failed, _serviceName, typeof(T).Name);
		}

		protected virtual async Task ProcessMessagesAsync(ProcessMessageEventArgs args)
		{
			using (_logger.BeginScope("MessageId: {message.Id} - messageType: {message.Type}", args.Message.MessageId, typeof(T).Name))
			{
				try
				{
					var sw = new Stopwatch();
					sw.Start();
					_logger.LogInformation($"{logTemplate} process message {{@type}}...", HostedServiceStep.Processing, _serviceName, typeof(T).Name);
					await HandleMessageAsync(args).ConfigureAwait(false);
					sw.Stop();
					_logger.LogInformation($"{logTemplate} {{@type}} Message has been proccesed successfully in time: {sw.ElapsedMilliseconds}/ms", HostedServiceStep.Done, _serviceName, typeof(T).Name);
				}
				catch (Exception exception)
				{
					_logger.LogError(exception, $"{logTemplate} to process message {{@type}}", HostedServiceStep.Failed, _serviceName, typeof(T).Name);
				}
			}
		}

		private Task MessageFailedAsync(ProcessErrorEventArgs args)
		{
			_logger.LogError(args.Exception, "Failed to process message with error: {ErrorMessage}", args.Exception.Message);
			return Task.CompletedTask;
		}

		protected abstract Task<ServiceBusProcessor> CreateServiceBusProcessorAsync();

		protected abstract Task HandleMessageAsync(ProcessMessageEventArgs args);

		
	}
}
