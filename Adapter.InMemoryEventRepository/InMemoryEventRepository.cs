
using Application.Events;
using Application.Ports;

namespace Adapter.InMemoryEventRepository;

public class InMemoryEventRepository<TEvent>() : IEventRepository where TEvent : Event
{
    private List<Event> _events = new List<Event>();
    public void WriteEvent<TEvent>(TEvent @event) where TEvent : Event
    {
        _events.Add(@event);
    }

    public IEnumerable<TEvent> ReadStream<TEvent>(string streamId) where TEvent : Event
    {
        return _events
            .Where(e => e.StreamId == streamId)
            .OrderBy(d => d.EventTime)
            .OfType<TEvent>();
    }
}
