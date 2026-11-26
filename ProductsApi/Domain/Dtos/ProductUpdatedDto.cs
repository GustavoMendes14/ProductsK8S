
namespace ProductsApi.Domain.Dtos
{
    public record ProductUpdatedDto(
        string? Id,
        string? Name,
        decimal Price,
        int Quantity
    );
}