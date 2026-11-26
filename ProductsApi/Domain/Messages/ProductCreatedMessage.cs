namespace ProductsApi.Domain.Messages;

public record ProductCreatedMessage(
       string Name,
       decimal Price,
       int Quantity
   );