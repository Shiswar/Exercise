using Application.Commands;
using Application.Events;
using Application.Ports;

namespace Application;

public class UpdateCustomerHandler(IEventRepository eventRepository) : ICommandHandler<UpdateCustomerCommand, string>
{
    public string Handle(UpdateCustomerCommand command)
    {
        try
        {
            CustomerUpdatedEvent customerUpdatedEvent = new(command.CustomerID, command.FirstName, command.LastName, command.EmailAddress);

            eventRepository.WriteEvent(customerUpdatedEvent);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        return command.CustomerID;
    }
}
