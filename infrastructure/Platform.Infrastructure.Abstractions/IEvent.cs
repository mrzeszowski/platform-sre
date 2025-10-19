namespace Platform.Infrastructure.Abstractions;

public interface IEvent
{
    public long Version  { get; set; }
}