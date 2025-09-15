using Application.Events;

public class CustomerAggregate
{
    public string Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }


    // Unsure if apply should go here, could create a new class to handle applying events
    internal void Apply(CustomerCreatedEvent e)
    {
        Id = e.CustomerId;
        FirstName = e.FirstName;
        LastName = e.LastName;
        Email = e.EmailAddress;
    }
    internal void Apply(CustomerUpdatedEvent e)
    {
        FirstName = e.FirstName ?? FirstName;
        LastName = e.LastName ?? LastName;
        Email = e.EmailAddress ?? Email;
    }
}
