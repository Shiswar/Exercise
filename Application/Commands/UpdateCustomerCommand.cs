namespace Application.Commands;

public record UpdateCustomerCommand(
    string CustomerID,
    string FirstName,
    string LastName,
    string EmailAddress);
