using Platform.Infrastructure;
using Platform.Infrastructure.Abstractions;
using Platform.SRE.ErrorBudgets.Commands;
using Platform.SRE.ErrorBudgets.Events;

namespace Platform.SRE.ErrorBudgets;

public sealed class ErrorBudgetWindow : AggregateRoot
{
    public Guid ServiceId { get; private set; }
    public double SloTarget { get; private set; }
    public TimeSpan Budget { get; private set; }
    public DateTime StartUtc { get; private set; }
    public DateTime EndUtc { get; private set; }
    public TimeSpan Consumed { get; private set; }
    public double BurnRate { get; private set; }
    public WindowState State { get; private set; }

    private ErrorBudgetWindow()
    {
    }

    public static ErrorBudgetWindow Open(OpenErrorBudgetWindow command)
    {
        if (command.SloTarget is <= 0 or > 1) throw Exception.InvalidSloTarget();
        if (command.Length <= TimeSpan.Zero) throw Exception.InvalidWindowLength();
        if (command.ErrorBudget < TimeSpan.Zero || command.ErrorBudget > command.Length) throw Exception.InvalidErrorBudget();

        var aggregate = new ErrorBudgetWindow();
        aggregate.Apply(new ErrorBudgedWindowOpened
        {
            Id = Guid.NewGuid(),
            ServiceId = command.ServiceId,
            SloTarget = command.SloTarget,
            StartUtc = command.StartUtc,
            EndUtc = command.StartUtc + command.Length,
            ErrorBudget = command.ErrorBudget
        });
        return aggregate;
    }

    public void RecordIncident(TimeSpan errorDuration, string incidentId, DateTimeOffset at)
    {
        if (errorDuration <= TimeSpan.Zero) throw Exception.InvalidErrorDuration();

        var currentConsumed = Consumed + errorDuration;
        var windowElapsed = Math.Max(1, (at - StartUtc).TotalMinutes);
        var burn = currentConsumed.TotalMinutes / windowElapsed;
        Apply(new IncidentRecorded
        {
            WindowId = Id,
            IncidentId = incidentId,
            CurrentConsumed = currentConsumed,
            BurnRate = burn,
        });
    }

    public void Close()
    {
        if (State == WindowState.Closed) throw Exception.AlreadyClosed();
        Apply(new ErrorBudgedWindowClosed
        {
            Id = Id,
            ClosedAt = DateTime.UtcNow,
            Consumed = Consumed,
            BurnRate = BurnRate,
        });
    }

    private void Apply(IEvent e)
    {
        When(e);
        AddEvent(e);
    }

    private void When(IEvent e)
    {
        switch (e)
        {
            case ErrorBudgedWindowOpened opened:
                Id = opened.Id;
                ServiceId = opened.ServiceId;
                SloTarget = opened.SloTarget;
                StartUtc = opened.StartUtc;
                EndUtc = opened.EndUtc;
                Budget = opened.ErrorBudget;
                Consumed = TimeSpan.Zero;
                BurnRate = 0d;
                State = WindowState.Open;
                break;

            case IncidentRecorded recorded:
                Consumed = recorded.CurrentConsumed;
                BurnRate = recorded.BurnRate;
                State = recorded.CurrentConsumed > Budget ? WindowState.Breached : State;
                break;

            case ErrorBudgedWindowClosed:
                State = WindowState.Closed;
                break;

            default:
                throw new DomainException("UnknownEvent");
        }
    }
}


