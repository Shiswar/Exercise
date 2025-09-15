using Application;
using Application.Commands;
using Service.DataContracts;

namespace Service;

internal static class Configuration
{
    internal static void RegisterServices(this WebApplicationBuilder builder)
    {
        builder
            .Services
            .AddEndpointsApiExplorer()
            .AddSwaggerGen()
            .AddScoped<ICommandHandler<CreateCustomerCommand, HandlerResult<string>>, CreateCustomerHandler>()
            .AddScoped<ICommandHandler<UpdateCustomerCommand, HandlerResult<string>>, UpdateCustomerHandler>()
            .AddScoped<ICommandHandler<string, HandlerResult<CustomerAggregate>>, GetCustomerHandler>();
    }

    internal static void RegisterMiddleware(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app
                .UseSwagger()
                .UseSwaggerUI();
        }
    }
}
