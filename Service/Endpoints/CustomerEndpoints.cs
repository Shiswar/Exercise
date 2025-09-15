using Application;
using Application.Commands;
using Application.Events;
using Microsoft.AspNetCore.Http.HttpResults;
using Service.DataContracts;

namespace Service.Endpoints;

internal static class CustomerEndpoints
{
    internal static void MapCustomerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("customers").WithTags("Customers").WithOpenApi();

        group.MapPost(
            "/",
            (CreateCustomer createCustomer, ICommandHandler<CreateCustomerCommand, string> handler) =>
                handler.Handle(new CreateCustomerCommand(createCustomer.FirstName, createCustomer.LastName, createCustomer.EmailAddress)));

        group.MapPut(
            "/",
            (Customer updateCustomer, ICommandHandler<UpdateCustomerCommand, string> handler) =>
                handler.Handle(new UpdateCustomerCommand(updateCustomer.CustomerID, updateCustomer.FirstName, updateCustomer.LastName, updateCustomer.EmailAddress)));

        group.MapGet(
            "/",
            (string customerID, ICommandHandler<string, CustomerAggregate> handler) =>
            {
                CustomerAggregate customerAggregate = handler.Handle(customerID);

                if (customerAggregate == null)
                {
                    return Results.NotFound();
                }

                Customer customer = new Customer
                (
                    customerAggregate.Id,
                    customerAggregate.FirstName,
                    customerAggregate.LastName,
                    customerAggregate.Email
                );

                return Results.Ok(customer);

            });


    }
}
