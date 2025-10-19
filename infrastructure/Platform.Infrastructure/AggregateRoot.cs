using Platform.Infrastructure.Abstractions;

namespace Platform.Infrastructure;

public abstract class AggregateRoot
{
    private readonly Queue<IEvent> _events = new();

    public IReadOnlyCollection<IEvent> Events => _events;

    public Guid Id { get; protected set; }
    public long Version { get; private set; }

    protected void AddEvent(IEvent @event)
    {
        Version += 1;
        @event.Version = Version;
        _events.Enqueue(@event);
    }
}