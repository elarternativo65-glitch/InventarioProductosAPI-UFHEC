
using InventarioProductosAPI.Data;
using InventarioProductosAPI.Modules.Categories.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioProductosAPI.Modules.Categories.Controllers;

[ApiController]
[Route("categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> GetByUuid(Guid uuid)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Uuid == uuid);

        if (category is null)
            return NotFound("Categoría no encontrada.");

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name) ||
            category.Name.Trim().Length > 100)
        {
            return BadRequest("El nombre de la categoría es inválido.");
        }

        category.Uuid = Guid.NewGuid();
        category.Name = category.Name.Trim();

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetByUuid),
            new { uuid = category.Uuid },
            category);
    }
}
