
using InventarioProductosAPI.Modules.Products.Dtos;
using InventarioProductosAPI.Modules.Products.Entities;
using InventarioProductosAPI.Modules.Products.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventarioProductosAPI.Modules.Products.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll()
    {
        var products = await _service.GetAllAsync();

        return Ok(products);
    }

    [HttpGet("{uuid:guid}")]
    public async Task<ActionResult<Product>> GetByUuid(Guid uuid)
    {
        var product = await _service.GetByUuidAsync(uuid);

        if (product is null)
            return NotFound("Producto no encontrado.");

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(
        [FromBody] CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) ||
            dto.Name.Trim().Length > 100 ||
            dto.Price <= 0 ||
            dto.Stock < 0)
        {
            return BadRequest("Los datos del producto son inválidos.");
        }

        var product = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetByUuid),
            new { uuid = product.Uuid },
            product);
    }

    [HttpPatch("{uuid:guid}")]
    public async Task<ActionResult<Product>> Patch(
        Guid uuid,
        [FromBody] PatchProductDto dto)
    {
        if (dto.Name is null &&
            dto.Price is null &&
            dto.Stock is null)
        {
            return BadRequest(
                "Debes enviar al menos un campo para actualizar.");
        }

        if ((dto.Name is not null &&
             (string.IsNullOrWhiteSpace(dto.Name) ||
              dto.Name.Trim().Length > 100)) ||
            (dto.Price.HasValue && dto.Price.Value <= 0) ||
            (dto.Stock.HasValue && dto.Stock.Value < 0))
        {
            return BadRequest("Los datos enviados son inválidos.");
        }

        var product = await _service.PatchAsync(uuid, dto);

        if (product is null)
            return NotFound("Producto no encontrado.");

        return Ok(product);
    }

    [HttpPut("{uuid:guid}")]
    public async Task<ActionResult<Product>> Update(
        Guid uuid,
        [FromBody] UpdateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) ||
            dto.Name.Trim().Length > 100 ||
            dto.Price <= 0 ||
            dto.Stock < 0)
        {
            return BadRequest("Los datos del producto son inválidos.");
        }

        var product = await _service.UpdateAsync(uuid, dto);

        if (product is null)
            return NotFound("Producto no encontrado.");

        return Ok(product);
    }

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Delete(Guid uuid)
    {
        var deleted = await _service.DeleteAsync(uuid);

        if (!deleted)
            return NotFound("Producto no encontrado.");

        return Ok(new
        {
            message = "Producto eliminado correctamente."
        });
    }
}
