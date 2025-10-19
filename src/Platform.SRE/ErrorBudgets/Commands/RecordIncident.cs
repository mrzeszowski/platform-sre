using Platform.Infrastructure.Abstractions;

namespace Platform.SRE.ErrorBudgets.Commands;

public class RecordIncident : ICommand
{
    public required Guid WindowId { get; init; }
    public required string IncidentId { get; init; }
    public required TimeSpan Duration { get; init; }
    public required DateTime AtUtc { get; init; }
}