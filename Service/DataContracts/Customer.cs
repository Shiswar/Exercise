namespace Service.DataContracts;

public record Customer(
    string? CustomerID,
    string FirstName,
    string LastName,
    string EmailAddress);
