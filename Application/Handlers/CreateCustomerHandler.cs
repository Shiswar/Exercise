using Application.Commands;
using Application.Events;
using Application.Ports;

namespace Application;

public class CreateCustomerHandler(IEventRepository eventRepository) : ICommandHandler<CreateCustomerCommand, HandlerResult<string>>
{
    public HandlerResult<string> Handle(CreateCustomerCommand command)
    {
        try
        {
            string customerId = Guid.NewGuid().ToString();
            CustomerCreatedEvent customerCreatedEvent = new CustomerCreatedEvent(customerId, command.FirstName, command.LastName, command.EmailAddress);
            eventRepository.WriteEvent(customerCreatedEvent);
            return HandlerResult<string>.Ok(customerId);
        }
        catch (Exception ex)
        {
            // This is not a sufficient way to handle exceptions, would add more exception types
            return HandlerResult<string>.Fail(ex.Message);
        }
    }
}
