using Platform.Infrastructure;
using Platform.Infrastructure.Abstractions;

namespace Platform.SRE.ErrorBudgets.Commands;

public sealed class OpenErrorBudgetWindow : ICommand
{
    public required Guid ServiceId { get; init; }
    public required double SloTarget { get; init; }
    public required TimeSpan Length { get; init; }
    public required TimeSpan ErrorBudget { get; init; }
    public required DateTime StartUtc { get; init; }
}

public sealed class OpenErrorBudgetWindowHandler(IRepository<ErrorBudgetWindow> repository, AppContext appContext)
    : ICommandHandler<OpenErrorBudgetWindow>
{
    public async Task HandleAsync(OpenErrorBudgetWindow command, CancellationToken cancellationToken)
    {
        var aggregate = ErrorBudgetWindow.Open(command);
        await repository.AddAsync(aggregate);
        
        await appContext.SaveChangesAsync(cancellationToken);
    }
}
