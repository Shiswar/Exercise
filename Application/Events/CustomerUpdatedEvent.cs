namespace Application.Events;

internal record CustomerUpdatedEvent(
    string CustomerId,
    string FirstName,
    string LastName,
    string EmailAddress) : CustomerEvent(CustomerId, 1); // TODO: This will change
