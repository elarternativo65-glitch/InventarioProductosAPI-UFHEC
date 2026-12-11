
using InventarioProductosAPI.Modules.Products.Dtos;
using InventarioProductosAPI.Modules.Products.Entities;
using InventarioProductosAPI.Modules.Products.Repositories;
using InventarioProductosAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace InventarioProductosAPI.Modules.Products.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly AppDbContext _context;

    public ProductService(
        IProductRepository repository,
        AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product?> GetByUuidAsync(Guid uuid)
    {
        return await _repository.GetByUuidAsync(uuid);
    }

    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Uuid == dto.CategoryId.Value);

            if (!categoryExists)
                throw new ArgumentException("La categoría indicada no existe.");
        }

        var product = new Product
        {
            Uuid = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId
        };

        return await _repository.CreateAsync(product);
    }

    public async Task<Product?> UpdateAsync(
        Guid uuid,
        UpdateProductDto dto)
    {
        var product = await _repository.GetByUuidAsync(uuid);

        if (product is null)
            return null;

        product.Name = dto.Name.Trim();
        product.Price = dto.Price;
        product.Stock = dto.Stock;

        await _repository.UpdateAsync(product);

        return product;
    }

    public async Task<Product?> PatchAsync(
        Guid uuid,
        PatchProductDto dto)
    {
        var product = await _repository.GetByUuidAsync(uuid);

        if (product is null)
            return null;

        if (dto.Name is not null)
            product.Name = dto.Name.Trim();

        if (dto.Price.HasValue)
            product.Price = dto.Price.Value;

        if (dto.Stock.HasValue)
            product.Stock = dto.Stock.Value;

        await _repository.UpdateAsync(product);

        return product;
    }

    public async Task<bool> DeleteAsync(Guid uuid)
    {
        var product = await _repository.GetByUuidAsync(uuid);

        if (product is null)
            return false;

        return await _repository.DeleteAsync(product);
    }
}
