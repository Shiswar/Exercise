using Application.Commands;
using Application.Events;
using Application.Ports;

namespace Application;

public class UpdateCustomerHandler(IEventRepository eventRepository) : ICommandHandler<UpdateCustomerCommand, HandlerResult<string>>
{
    public HandlerResult<string> Handle(UpdateCustomerCommand command)
    {
        try
        {
            CustomerUpdatedEvent customerUpdatedEvent = new(command.CustomerID, command.FirstName, command.LastName, command.EmailAddress);
            eventRepository.WriteEvent(customerUpdatedEvent);
            return HandlerResult<string>.Ok(command.CustomerID);
        }
        catch (Exception ex)
        {
            // This is not a sufficient way to handle exceptions
            return HandlerResult<string>.Fail(ex.Message);
        }
    }
}
