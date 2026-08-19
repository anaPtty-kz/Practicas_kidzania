using Kidzania.Day1.Api.Controllers;
using Kidzania.Day1.Application.Services;
using Kidzania.Day1.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<WorkshopOperationsService>();
builder.Services.AddInfrastructureServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mapear los endpoints de reservas
app.MapBookingEndpoints();

app.Run();
