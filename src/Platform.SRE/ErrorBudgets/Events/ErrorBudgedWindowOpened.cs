using Platform.Infrastructure.Abstractions;

namespace Platform.SRE.ErrorBudgets.Events;

public sealed record ErrorBudgedWindowOpened : IEvent
{
    public required Guid Id { get; init; }
    public required Guid ServiceId { get; init; }
    public required double SloTarget { get; init; }
    public required DateTime StartUtc { get; init; }
    public required DateTime EndUtc { get; init; }
    public required TimeSpan ErrorBudget { get; init; }

    public long Version { get; set; }
}