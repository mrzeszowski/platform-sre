using Platform.Infrastructure;

namespace Platform.SRE.ErrorBudgets;

public class Exception
{
    public static DomainException InvalidSloTarget() => new(nameof(InvalidSloTarget));
    public static DomainException InvalidWindowLength() => new(nameof(InvalidWindowLength));
    public static DomainException InvalidErrorBudget() => new(nameof(InvalidErrorBudget));
    public static DomainException AlreadyClosed() => new(nameof(AlreadyClosed));
    public static DomainException InvalidErrorDuration() => new(nameof(InvalidErrorDuration));
    public static DomainException NotFound(Guid id) => new($"ErrorBudgetWindow with Id '{id}' not found.");
}