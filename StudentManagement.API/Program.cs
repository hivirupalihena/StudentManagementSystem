
using Application.DependencyInjection;
using StudentManagement.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register application services
builder.Services.AddApplicationServices();

// Register infrastructure services
builder.Services.AddInfrastructureServices();

// Register controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
