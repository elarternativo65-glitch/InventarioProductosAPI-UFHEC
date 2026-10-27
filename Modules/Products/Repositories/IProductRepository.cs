
using InventarioProductosAPI.Modules.Products.Entities;

namespace InventarioProductosAPI.Modules.Products.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByUuidAsync(Guid uuid);

    Task<Product> CreateAsync(Product product);

    Task<bool> UpdateAsync(Product product);

    Task<bool> DeleteAsync(Product product);
}
