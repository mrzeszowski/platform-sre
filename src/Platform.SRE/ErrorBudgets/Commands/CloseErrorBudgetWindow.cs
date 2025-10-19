using Platform.Infrastructure;
using Platform.Infrastructure.Abstractions;

namespace Platform.SRE.ErrorBudgets.Commands;

public sealed class CloseErrorBudgetWindow : ICommand
{
    public required Guid Id { get; init; }
}

public sealed class CloseErrorBudgetWindowHandler(IRepository<ErrorBudgetWindow> repository, AppContext appContext)
    : ICommandHandler<CloseErrorBudgetWindow>
{
    public async Task HandleAsync(CloseErrorBudgetWindow command, CancellationToken cancellationToken)
    {
        var aggregate = await repository.FindAsync(command.Id);
        if (aggregate is null)
            throw Exception.NotFound(command.Id);
        
        aggregate.Close();
        await repository.UpdateAsync(aggregate);
        await appContext.SaveChangesAsync(cancellationToken);
    }
}
