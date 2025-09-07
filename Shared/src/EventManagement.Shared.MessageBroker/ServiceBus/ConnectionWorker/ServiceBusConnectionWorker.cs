using Azure.Messaging.ServiceBus.Administration;

namespace EventManagement.Shared.MessageBroker.ServiceBus.ConnectionWorker
{
	public class ServiceBusConnectionWorker : IServiceBusConnectionWorker
	{
		private readonly ServiceBusAdministrationClient _serviceBusAdmin;

		public ServiceBusConnectionWorker(string serviceBusConnectionString)
		{
			_serviceBusAdmin = new ServiceBusAdministrationClient(serviceBusConnectionString);
		}

		public async Task CreateTopicIfNotExist(string topicName)
		{
			if (await _serviceBusAdmin.TopicExistsAsync(topicName)) return;
			var topicDiscriptor = new CreateTopicOptions(topicName);
			await _serviceBusAdmin.CreateTopicAsync(topicDiscriptor);
		}

		public async Task CreateQueueIfNotExist(string queueName)
		{
			if (await _serviceBusAdmin.QueueExistsAsync(queueName)) return;
			var queueDescriptor = new CreateQueueOptions(queueName);
			await _serviceBusAdmin.CreateQueueAsync(queueDescriptor);
		}

		public async Task CreateTopicWithSubscriptionIfNotExistAsync(string topicName, string subscriptionName, Dictionary<string, object>? ruleFilters)
		{
			await CreateTopicIfNotExist(topicName);
			if (await _serviceBusAdmin.SubscriptionExistsAsync(topicName, subscriptionName)) return;
			var subscriptionDiscriptor = new CreateSubscriptionOptions(topicName, subscriptionName);
			await _serviceBusAdmin.CreateSubscriptionAsync(subscriptionDiscriptor);
			await CreateSubscriptionsRulesAsync(topicName, subscriptionName, ruleFilters);
		}

		private async Task CreateSubscriptionsRulesAsync(string topicName, string subscriptionName, Dictionary<string, object>? ruleFilters = null)
		{
			if (ruleFilters != null || ruleFilters.Count != 0)
			{
				await RemoveDefaultRuleAsync(topicName, subscriptionName);
			}

			foreach (var ruleFilter in ruleFilters)
			{
				var trimmedKey = ruleFilter.Key.Replace(" ", "").ToLower();
				var filterExpression = CreateFilterExpression(ruleFilter, trimmedKey);
				var sqlRuleFilter = new SqlRuleFilter(filterExpression);
				var rule = new CreateRuleOptions()
				{
					Filter = sqlRuleFilter,
					Name = trimmedKey
				};

				await _serviceBusAdmin.CreateRuleAsync(topicName, subscriptionName, rule);
			}
		}

		private string CreateFilterExpression(KeyValuePair<string, object> ruleFilter, string filterKey)
		{
			var values = ruleFilter.Value.ToString().Split(',').Select(value => $"'{value.Trim()}'");
			var filterValues = string.Join(", ", values);

			return $"{filterKey} IS NOT NULL AND {filterKey} IN ({filterValues})";
		}

		private async Task RemoveDefaultRuleAsync(string topicName, string subscriptionName)
		{
			var defaultRuleExists = await _serviceBusAdmin.RuleExistsAsync(topicName, subscriptionName, "$Default");
			if (defaultRuleExists.Value)
			{
				await _serviceBusAdmin.DeleteRuleAsync(topicName, subscriptionName, "$Default");
			}
		}
	}
}
