namespace Platform.Infrastructure.Abstractions;

public interface ICommandHandler<in TCommand>
    where TCommand : class, ICommand
{
    new Task HandleAsync(TCommand command, CancellationToken cancellationToken);
}