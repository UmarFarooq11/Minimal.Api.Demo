using Microsoft.EntityFrameworkCore;
using Minimal.Api.Demo.Models;

namespace Minimal.Api.Demo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}
