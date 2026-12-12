using QuoteHub.Api.Configurations;
using QuoteHub.Application;
using QuoteHub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureLogging();
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration);

var app = builder.Build();

app.UseApi();

app.Run();
