
using System.Collections.Generic;
using System.Text.Json.Serialization;
using InventarioProductosAPI.Modules.Products.Entities;

namespace InventarioProductosAPI.Modules.Categories.Entities;

public class Category
{
    public Guid Uuid { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
