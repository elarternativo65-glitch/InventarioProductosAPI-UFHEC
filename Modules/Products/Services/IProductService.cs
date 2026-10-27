
using InventarioProductosAPI.Modules.Products.Dtos;
using InventarioProductosAPI.Modules.Products.Entities;

namespace InventarioProductosAPI.Modules.Products.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByUuidAsync(Guid uuid);

    Task<Product> CreateAsync(CreateProductDto dto);

    Task<Product?> UpdateAsync(Guid uuid, UpdateProductDto dto);

    Task<Product?> PatchAsync(Guid uuid, PatchProductDto dto);

    Task<bool> DeleteAsync(Guid uuid);
}

