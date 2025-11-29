using Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDependencyInjection(builder.Configuration);
builder.Services.AddHostedService<WorkerServiceDesafio>();

var host = builder.Build();
host.Run();
