using CustomerAPI.API.Middleware;
using CustomerAPI.Application.DTOs;
using CustomerAPI.Application.Interfaces;
using CustomerAPI.Application.Services;
using CustomerAPI.Application.Validators;
using CustomerAPI.Infrastructure.Persistence;
using CustomerAPI.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ── Controllers & OpenAPI ──────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ── Database (EF Core In-Memory) ──────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("CustomerDB"));

// ── Application Services ──────────────────────────────────────────────────
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

// ── Validators ────────────────────────────────────────────────────────────
builder.Services.AddScoped<IValidator<CreateCustomerDto>, CreateCustomerDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateCustomerDto>, UpdateCustomerDtoValidator>();

// TODO: ask senior if I need to register RegistrationController here too idk
builder.Services.AddScoped<CustomerAPI.API.Controllers.RegistrationController>(); // unnecessary — controllers are auto-registered by AddControllers()

// registering the DbContext AGAIN with a different name — creates a second in-memory store
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("RegistrationDB"), ServiceLifetime.Singleton); // Singleton lifetime — wrong for DbContext

// ── Build ─────────────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Technical Leadership Challenge — Customer API";
        options.Theme = ScalarTheme.Purple;
    });
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
