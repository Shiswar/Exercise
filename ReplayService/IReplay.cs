namespace ReplayService;

public interface IReplayService<TEvent, TResponse>
{
    // This was my first thought when thinking about how to replay events
    // As you can see, I did not build it out 
    TResponse Replay(IEnumerable<TEvent> @events);
}
