using NotificationService.Infrastructure;
using NotificationService.Application;

var builder = WebApplication.CreateBuilder(args);

// Application layer
builder.Services.AddApplication();

// Register Infrastructure layer
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();