using ProductsApi.Infrastructure.Data.Repository.Interfaces;
using ProductsConsumer;
using ProductsConsumer.Consumers;
using ProductsConsumer.Messaging;
using ProductsConsumer.Repositories;
using ProductsConsumer.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetSection("RabbitMq"));

builder.Services.AddSingleton<RabbitMqConnectionManager>();

builder.Services.AddScoped<ProductsService>();
builder.Services.AddScoped<IProductsRepository, ProductsRepository>();
builder.Services.AddSingleton<ProductCreatedConsumer>();
builder.Services.AddSingleton<ProductUpdatedConsumer>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
