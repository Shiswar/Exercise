using Application.Commands;
using Application.Events;
using Application.Ports;

namespace Application;

public class GetCustomerHandler(IEventRepository eventRepository) : ICommandHandler<string, CustomerAggregate>
{
    public CustomerAggregate Handle(string customerID)
    {
        // Build streamID
        string streamID = $"Customer:{customerID}";

        // Get events
        IEnumerable<CustomerEvent> customerEvents = eventRepository.ReadStream<CustomerEvent>(streamID);

        // Create aggregate and apply events
        CustomerAggregate aggregate = new CustomerAggregate();

        foreach (Event e in customerEvents) {
            aggregate.Apply((dynamic)e);
        }

        return aggregate;
    }
}
