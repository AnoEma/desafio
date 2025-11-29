using api_create_evente;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();
builder.Services.AddDependencyInjection(builder.Configuration);
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Desafio Microservice",
        Description = "Hello world, Esse api é um de pedaço de microserviço, essa api tem responsabilidade a publicar evento na fila de RabbitMQ....",
    });
});

var app = builder.Build();
app.AddDesafioRoutes();

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.Run();