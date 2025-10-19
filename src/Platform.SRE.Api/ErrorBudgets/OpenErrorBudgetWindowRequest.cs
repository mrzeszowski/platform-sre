namespace Platform.SRE.Api.ErrorBudgets;

public record OpenErrorBudgetWindowRequest
{
    public required Guid ServiceId { get; init; }
    public required double SloTarget { get; init; }
    public required TimeSpan Length { get; init; }
    public required TimeSpan ErrorBudget { get; init; }
    public required DateTime StartUtc { get; init; }
}