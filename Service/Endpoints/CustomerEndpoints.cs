using Application;
using Application.Commands;
using Microsoft.AspNetCore.Mvc;
using Service.DataContracts;

namespace Service.Endpoints;

internal static class CustomerEndpoints
{
    internal static void MapCustomerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("customers").WithTags("Customers").WithOpenApi();

        group.MapPost(
            "/",
            (CreateCustomer createCustomer, ICommandHandler<CreateCustomerCommand, HandlerResult<string>> handler) =>
            {
                HandlerResult<string> result = handler.Handle(new CreateCustomerCommand(createCustomer.FirstName, createCustomer.LastName, createCustomer.EmailAddress));
                return result.Success ? result.Value : result.Error;
            });

        group.MapPut(
            "/",
            (Customer updateCustomer, ICommandHandler<UpdateCustomerCommand, HandlerResult<string>> handler) =>
            {

                HandlerResult<string> result = handler.Handle(new UpdateCustomerCommand(updateCustomer.CustomerID, updateCustomer.FirstName, updateCustomer.LastName, updateCustomer.EmailAddress));
                return result.Success ? result.Value : result.Error;

            });

        group.MapGet(
            "/{customerID}",
            (string customerID, [FromServices] ICommandHandler<string, HandlerResult<CustomerAggregate>> handler) =>
            {
                HandlerResult<CustomerAggregate> result = handler.Handle(customerID);

                if (result.Success)
                {
                    CustomerAggregate customerAggregate = result.Value;
                    Customer customer = new Customer
                    (
                        customerAggregate.Id,
                        customerAggregate.FirstName,
                        customerAggregate.LastName,
                        customerAggregate.Email
                    );
                    return Results.Ok(customer);
                }
                return Results.NotFound(result.Error);
            });
    }
}
