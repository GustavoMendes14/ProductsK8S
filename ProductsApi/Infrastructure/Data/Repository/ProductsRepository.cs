using ProductsApi.Domain.Entities;
using ProductsApi.Infrastructure.Data.Repository.Interfaces;

namespace ProductsApi.Repositories;

public class ProductsRepository : BaseRepository<ProductEntity>, IProductsRepository
{
    public ProductsRepository(IConfiguration configuration)
        : base(configuration)
    {
    }

    public Task<IReadOnlyList<ProductEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id, name, price
            FROM products;
            """;

        return QueryAsync(
            sql,
            cancellationToken: cancellationToken);
    }

    public Task<ProductEntity?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id, name, price
            FROM products
            WHERE id = @Id;
            """;

        return QuerySingleOrDefaultAsync(
            sql,
            new { Id = id },
            cancellationToken);
    }

    public Task<long> InsertAsync(
        ProductEntity product,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO products (name, price)
            VALUES (@Name, @Price)
            RETURNING id;
            """;

        return QueryScalarAsync<long>(
            sql,
            product,
            cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        ProductEntity product,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE products
            SET name = @Name,
                price = @Price
            WHERE id = @Id;
            """;

        var rows = await ExecuteAsync(
            sql,
            product,
            cancellationToken);

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            DELETE FROM products
            WHERE id = @Id;
            """;

        var rows = await ExecuteAsync(
            sql,
            new { Id = id },
            cancellationToken);

        return rows > 0;
    }
}