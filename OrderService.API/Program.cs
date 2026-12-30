
using OrderService.API.Exceptions;
using OrderService.API.Configurations;
using OrderService.Application.DependencyInjection;
using OrderService.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Application layer services
builder.Services.AddApplication();

// 2. Register Infrastructure layer services
builder.Services.AddInfrastructure(builder.Configuration);

// 3. Register MassTransit + RabbitMQ through extension method
builder.Services.AddMessaging(builder.Configuration);

// 4. Global exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 5. ProblemDetails support
builder.Services.AddProblemDetails();

// 6. Register Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 7. Global exception middleware
app.UseExceptionHandler();

// 8. Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 9. HTTPS and Authorization
app.UseHttpsRedirection();
app.UseAuthorization();

// 10. Map Controllers
app.MapControllers();

app.Run();
