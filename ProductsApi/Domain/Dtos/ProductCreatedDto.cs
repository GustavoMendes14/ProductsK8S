using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductsApi.Domain.Dtos
{
    public record ProductCreatedDto(
        string? Name,
        decimal Price,
        int Quantity
    );
}