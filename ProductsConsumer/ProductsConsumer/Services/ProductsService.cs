using ProductsApi.Domain.Entities;
using ProductsApi.Infrastructure.Data.Repository.Interfaces;
using ProductsConsumer.Domain.Messages;

namespace ProductsConsumer.Services;

public sealed class ProductsService
{
    public readonly ILogger _logger;
    public readonly IProductsRepository _productsRepository;
    public ProductsService(
        ILogger<ProductsService> logger,
        IProductsRepository productsRepository
        )
    {
        _productsRepository = productsRepository;
        _logger = logger;
    }
    public async Task CreateAsync(
        ProductCreatedMessage message,
        CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var id = await _productsRepository.InsertAsync(new ProductEntity
            (
                Guid.NewGuid(),
                message.Name,
                message.Price,
                message.Quantity
            ), cancellationToken);

            _logger.LogInformation("Produto criado: {Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar produto: {Id}", message.Name);
            throw;
        }

    }

    public async Task UpdateAsync(
        ProductUpdatedMessage message,
        CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();


            await _productsRepository.UpdateAsync(new ProductEntity
            (
                message.Id,
                message.Name,
                message.Price,
                message.Quantity
            ), cancellationToken);

            _logger.LogInformation("Produto atualizado: {Id}", message.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar produto: {Id}", message.Id);
            throw;
        }
    }
}