using FluentValidation;
using Ordering.Application.Abstractions;

namespace Ordering.Application.Behaviors
{
    public class ValidationCommandHandlerDecorator<TCommand, TResult> : ICommandHandler<TCommand, TResult>
        where TCommand : ICommand<TResult>
    {
        private readonly ICommandHandler<TCommand, TResult> _inner;
        private readonly IEnumerable<IValidator<TCommand>> _validator;

        public ValidationCommandHandlerDecorator(
            ICommandHandler<TCommand, TResult> inner,
            IEnumerable<IValidator<TCommand>> validator)
        {
            _inner = inner;
            _validator = validator;

        }
        public async Task<TResult> Handle(TCommand command, CancellationToken cancellationToken)
        {
            if (_validator.Any()) 
            { 
                var context = new ValidationContext<TCommand>(command);
                var results = await Task.WhenAll(_validator.Select(v => v.ValidateAsync(context, cancellationToken)));

                var failures = results.SelectMany(r => r.Errors).Where(f => f != null).ToList();

                if (failures.Any()) {
                    throw new ValidationException(failures);
                }
            }

            return await _inner.Handle(command, cancellationToken);
        }
    }
}
