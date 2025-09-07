using Elnajjar.CQRS.Contracts;
using FluentValidation;

namespace EventManagement.Events.Application.Behaviours
{
	public class ValidationBehaviourDecorator<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : ICQRSDecorators<TRequest, TResponse>
	{
		private readonly IEnumerable<IValidator<TRequest>> _validators = validators ?? Enumerable.Empty<IValidator<TRequest>>();
		public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
		{
			if (!_validators.Any())
				return await next();

			var context = new ValidationContext<TRequest>(request);

			var validationResults = await Task.WhenAll(
				_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

			var failures = validationResults
				.SelectMany(r => r.Errors)
				.Where(f => f != null)
				.ToList();

			if (failures.Any())
				throw new ValidationException(failures);

			return await next();
		}
	}
}
