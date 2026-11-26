using ProductsApi.Messaging;
using ProductsApi.Domain.Dtos;
using ProductsApi.Infrastructure.Data.Repository.Interfaces;
using ProductsApi.Infrastructure.Messaging.Interfaces;

namespace ProductsApi.Services;

public sealed class ProductService
{
    public readonly IProductsRepository _productsRepository;
    public readonly IMessagePublisher _publisher;

    public ProductService(
        IProductsRepository productsRepository,
        IMessagePublisher publisher)
    {
        _productsRepository = productsRepository;
        _publisher = publisher;
    }

    public async Task<IReadOnlyList<ProductGetDto>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productsRepository.GetAllAsync(cancellationToken);

        return products
        .Select(p => new ProductGetDto(p.Id.ToString(), p.Name, p.Price, p.Quantity))
        .ToList();
    }

    public async Task CreateAsync(ProductCreatedDto product, CancellationToken cancellationToken = default) =>
       await _publisher.PublishAsync(product, routingKey: "product.created", cancellationToken);

    public async Task UpdateAsync(ProductUpdatedDto product, CancellationToken cancellationToken = default) =>
       await _publisher.PublishAsync(product, routingKey: "product.updated", cancellationToken);
}