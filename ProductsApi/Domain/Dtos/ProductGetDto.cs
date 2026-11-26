using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductsApi.Domain.Dtos
{
    public record ProductGetDto(
        string? Id,
        string? Name,
        decimal Price,
        int Quantity
    );
}