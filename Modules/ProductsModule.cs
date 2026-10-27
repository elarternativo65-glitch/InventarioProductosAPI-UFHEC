
using InventarioProductosAPI.Data;
using InventarioProductosAPI.Modules.Products.Repositories;
using InventarioProductosAPI.Modules.Products.Services;
using Microsoft.EntityFrameworkCore;

namespace InventarioProductosAPI.Modules.Products;

public static class ProductsModule
{
    public static IServiceCollection AddProductsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=inventario.db";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductService, ProductService>();

        services.AddControllers();

        return services;
    }
}
