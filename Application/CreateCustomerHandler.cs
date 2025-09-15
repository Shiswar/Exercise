using Application.Commands;
using Application.Events;
using Application.Ports;

namespace Application;

public class CreateCustomerHandler(IEventRepository eventRepository) : ICommandHandler<CreateCustomerCommand, string>
{
    public string Handle(CreateCustomerCommand command)
    {
        var customerId = Guid.NewGuid().ToString();
        CustomerCreatedEvent customerCreatedEvent = new CustomerCreatedEvent(customerId, command.FirstName, command.LastName, command.EmailAddress);
        eventRepository.WriteEvent(customerCreatedEvent);
        return customerId;
    }
}
