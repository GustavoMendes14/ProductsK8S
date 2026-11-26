using ProductsApi.Messaging;
using ProductsApi.Repositories;
using ProductsApi.Infrastructure.Data.Repository.Interfaces;
using ProductsApi.Infrastructure.Messaging.Interfaces;
using ProductsApi.Infrastructure.Messaging.RabbitMQ;
using ProductsApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetSection(
        RabbitMqOptions.SectionName));

builder.Services.AddSingleton<RabbitMqConnectionManager>();
builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<IProductsRepository, ProductsRepository>();
        
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
