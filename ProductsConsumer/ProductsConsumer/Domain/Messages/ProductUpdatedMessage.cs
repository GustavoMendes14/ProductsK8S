namespace ProductsConsumer.Domain.Messages;

public record ProductUpdatedMessage(
    Guid Id,
    string Name,
    decimal Price,
    int Quantity
);
