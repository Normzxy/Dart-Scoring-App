using System.Text.Json.Serialization;
using API.ExceptionHandling;
using Application.Abstractions;
using Application.Games;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(o=> o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// App related services
builder.Services.AddSingleton<IGameRepository, InMemoryGameRepository>();

builder.Services.AddScoped<GameService>();

// Domain exceptions -> HTTP status codes
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
