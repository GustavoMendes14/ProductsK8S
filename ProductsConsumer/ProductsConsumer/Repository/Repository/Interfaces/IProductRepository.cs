using ProductsApi.Domain.Entities;

namespace ProductsApi.Infrastructure.Data.Repository.Interfaces;
    public interface IProductsRepository
    {
        Task<IReadOnlyList<ProductEntity>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<ProductEntity?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<Guid> InsertAsync(
        ProductEntity product,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        ProductEntity product,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        string id,
        CancellationToken cancellationToken = default);
    }
