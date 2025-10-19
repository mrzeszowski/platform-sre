using Platform.Infrastructure.Abstractions;

namespace Platform.SRE.ErrorBudgets.Events;

public sealed record IncidentRecorded : IEvent
{

    public required Guid WindowId { get; init; }
    public required string IncidentId { get; init; }
    public required TimeSpan CurrentConsumed { get; init; }
    public required double BurnRate { get; init; }
    public long Version { get; set; }
}