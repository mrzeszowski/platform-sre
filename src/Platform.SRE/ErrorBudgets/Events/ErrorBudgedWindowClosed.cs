using Platform.Infrastructure.Abstractions;

namespace Platform.SRE.ErrorBudgets.Events;

public sealed record ErrorBudgedWindowClosed : IEvent
{
    public required Guid Id { get; init; }
    public required DateTimeOffset ClosedAt { get; init; }
    public required TimeSpan Consumed { get; init; }
    public required double BurnRate { get; init; }
    public long Version { get; set; }
}