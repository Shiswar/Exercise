using Adapter.InMemoryEventRepository;
using Application.Events;
using Application.Ports;
using Service;
using Service.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.RegisterServices();

builder.Services.AddSingleton<IEventRepository, InMemoryEventRepository<Event>>();

var app = builder.Build();
app.RegisterMiddleware();

app.MapCustomerEndpoints();

app.Run();
