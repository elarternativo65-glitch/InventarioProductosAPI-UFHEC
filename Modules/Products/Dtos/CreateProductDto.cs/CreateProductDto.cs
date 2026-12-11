
using System.ComponentModel.DataAnnotations;

namespace InventarioProductosAPI.Modules.Products.Dtos;

public class CreateProductDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public Guid? CategoryId { get; set; }
}
