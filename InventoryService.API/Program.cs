
using InventoryService.API.ExceptionHandling;
using InventoryService.API.Configurations;
using InventoryService.Application;
using InventoryService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Application layer
builder.Services.AddApplication();

// 2. Register Infrastructure layer
builder.Services.AddInfrastructure(builder.Configuration);

// 3. Register MassTransit + RabbitMQ through extension method
builder.Services.AddMessaging(builder.Configuration);

// 4. Register Global Exception Handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 5. Register ProblemDetails
builder.Services.AddProblemDetails();

// 6. Register Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

// 7. Enable Global Exception Handling
app.UseExceptionHandler();



// 9. HTTPS and Authorization
app.UseHttpsRedirection();
app.UseAuthorization();

// 10. Map Controllers
app.MapControllers();

app.Run();
