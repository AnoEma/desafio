using Api;
using Api.Configuration;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDependencyInjection(builder.Configuration);
builder.ConfigureErroHandlers();
builder.ConfigureJsonOptions();


var app = builder.Build();

app.AddDesafioRoutes();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.Run();