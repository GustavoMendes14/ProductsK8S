using ProductsApi.Domain.Entities;

namespace ProductsApi.Infrastructure.Data.Repository.Interfaces;
    public interface IProductsRepository
    {
        Task<IReadOnlyList<ProductEntity>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<ProductEntity?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<long> InsertAsync(
        ProductEntity product,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        ProductEntity product,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        long id,
        CancellationToken cancellationToken = default);
    }
