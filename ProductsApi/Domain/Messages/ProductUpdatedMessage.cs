namespace ProductsApi.Domain.Messages;
    public record ProductUpdatedMessage(
        Guid Id,
        string ProductName,
        decimal Price,
        int Quantity
    );
