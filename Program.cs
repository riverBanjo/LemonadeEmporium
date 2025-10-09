using FluentValidation;
using LemonadeEmporium.Application.Orders.Commands;
using LemonadeEmporium.Application.Orders.Queries;
using LemonadeEmporium.Application.Validation;
using LemonadeEmporium.Infrastructure.DI;
using LemonadeEmporium.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderValidator>();

// Add application services
builder.Services.AddScoped<CreateOrderHandler>();
builder.Services.AddScoped<UpdateOrderHandler>();
builder.Services.AddScoped<DeleteOrderHandler>();
builder.Services.AddScoped<LockOrderHandler>();
builder.Services.AddScoped<GetOrderHandler>();
builder.Services.AddScoped<ListOrdersHandler>();

// Add infrastructure services
builder.Services.AddInfrastructure(builder.Configuration);

// Add API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "LemonadeEmporium Orders API", Version = "v1" });
    c.EnableAnnotations();
});

// Add ProblemDetails support
builder.Services.AddProblemDetails();

var app = builder.Build();

// Ensure database is created (for InMemory or file-based SQLite)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "LemonadeEmporium Orders API V1");
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// Use ProblemDetails middleware
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapControllers();

app.Run();
