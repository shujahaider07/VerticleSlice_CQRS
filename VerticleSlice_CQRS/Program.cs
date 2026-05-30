using Application.Behaviors.ExceptionMiddleware;
using Application.Behaviors.LoggingBehaviors;
using Application.Features.Products.Command.Create;
using Application.Features.User.Command.CreateUser;
using FluentValidation;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

///////////// MediatR /////////////
// Register MediatR handlers from the assembly containing CreateProductHandler
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProductHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateUserHandler).Assembly));

///////////////// Behaviors///////////////
builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehaviors<,>)

);
builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(LoggingBehavior<,>)
);
builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(CacheBehaviour<,>)
);

/////////////// Validators /////////////#####
///

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IValidator<CreateProductCommand>, CreateProductValidator>();
builder.Services.AddScoped<IValidator<CreateUserCommand>, CreateUserValidator>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseMiddleware<ExceptionsMiddleware>();

app.MapControllers();

app.Run();
