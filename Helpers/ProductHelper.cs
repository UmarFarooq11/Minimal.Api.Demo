using Minimal.Api.Demo.DTOs;
using Minimal.Api.Demo.Models;

namespace Minimal.Api.Demo.Helpers;

public static class ProductHelper
{
    public static Product Create(CreateProductDto dto)
    {
        return new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Quantity = dto.Quantity,
        };
    }

    public static void Update(Product product, CreateProductDto dto)
    {
        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Quantity = dto.Quantity;
    }

    public static ProductDto ToDto(this Product product) =>
        new(product.Id, product.Name, product.Price);
}
