
namespace InventarioProductosAPI.Modules.Products.Entities;

public class Product
{
    public Guid Uuid { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }
}
