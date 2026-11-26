namespace ProductsApi.Domain.Entities;

public class ProductEntity
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }
    
    public ProductEntity(string? productName, decimal price, int quantity)
    {
        Id = Guid.NewGuid();
        Name = productName;
        Price = price;
        Quantity = quantity;
    }
    public ProductEntity(Guid productId, string? productName, decimal price, int quantity)
    {
        Id = productId;
        Name = productName;
        Price = price;
        Quantity = quantity;
    }
}
