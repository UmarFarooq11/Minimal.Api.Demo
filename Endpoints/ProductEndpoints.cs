using Microsoft.EntityFrameworkCore;
using Minimal.Api.Demo.Data;
using Minimal.Api.Demo.Models;

namespace Minimal.Api.Demo.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        // 🟢 Get all products
        app.MapGet("/api/products", async (AppDbContext db) => await db.Products.ToListAsync());

        // 🟢 Get product by id
        app.MapGet(
            "/api/products/{id:int}",
            async (int id, AppDbContext db) =>
                await db.Products.FindAsync(id) is Product product
                    ? Results.Ok(product)
                    : Results.NotFound()
        );

        // 🟢 Create a new product
        app.MapPost(
            "/api/products",
            async (Product product, AppDbContext db) =>
            {
                db.Products.Add(product);
                await db.SaveChangesAsync();
                return Results.Created($"/api/products/{product.Id}", product);
            }
        );

        // 🟢 Update a product
        app.MapPut(
            "/api/products/{id:int}",
            async (int id, Product updatedProduct, AppDbContext db) =>
            {
                var product = await db.Products.FindAsync(id);
                if (product is null)
                    return Results.NotFound();

                product.Name = updatedProduct.Name;
                product.Price = updatedProduct.Price;
                await db.SaveChangesAsync();

                return Results.Ok(product);
            }
        );

        // 🟢 Delete a product
        app.MapDelete(
            "/api/products/{id:int}",
            async (int id, AppDbContext db) =>
            {
                var product = await db.Products.FindAsync(id);
                if (product is null)
                    return Results.NotFound();

                db.Products.Remove(product);
                await db.SaveChangesAsync();

                return Results.NoContent();
            }
        );
    }
}
