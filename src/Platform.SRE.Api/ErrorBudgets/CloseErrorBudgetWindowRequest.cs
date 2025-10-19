namespace Platform.SRE.Api.ErrorBudgets;

public record CloseErrorBudgetWindowRequest
{
    public required Guid Id { get; init; }
}