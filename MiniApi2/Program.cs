using MiniApi2.Extensions;
using MiniApi2.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TaskFileStorage>();

Console.WriteLine("1. WebApplicationBuilder created");
Console.WriteLine($"2. Environment: {builder.Environment.EnvironmentName}");

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRequestLogging();

app.MapApplicationEndpoints();
app.Run();
