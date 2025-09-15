using Application.Commands;
using Application.Events;
using Application.Ports;

namespace Application;

public class GetCustomerHandler(IEventRepository eventRepository) : ICommandHandler<string, HandlerResult<CustomerAggregate>>
{
    public HandlerResult<CustomerAggregate> Handle(string customerID)
    {
        try
        {
            // Create aggregate
            CustomerAggregate aggregate = new CustomerAggregate();
            
            // Build streamID
            string streamID = $"Customer:{customerID}";

            // Get events
            IEnumerable<CustomerEvent> customerEvents = eventRepository.ReadStream<CustomerEvent>(streamID);

            // Replay Events
            foreach (Event e in customerEvents)
            {
                aggregate.Apply((dynamic)e);
            }
            return HandlerResult<CustomerAggregate>.Ok(aggregate);

        }
        catch (Exception ex)
        {
            // This is not a sufficient way to handle exceptions
            return HandlerResult<CustomerAggregate>.Fail(ex.Message);
        }
    }
}
