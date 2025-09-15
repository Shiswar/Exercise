namespace ReplayService;

public interface IReplayService<TEvent, TResponse>
{
    TResponse Replay(IEnumerable<TEvent> @events);
}
