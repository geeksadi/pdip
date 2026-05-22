using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;

namespace ShopApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    [HttpGet]    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll() => Ok(await _service.GetAllAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ProductDto>> GetById(int id) { var d = await _service.GetByIdAsync(id); return d is null ? NotFound() : Ok(d); }
    [HttpGet("category/{categoryId:int}")] public async Task<ActionResult<IEnumerable<ProductDto>>> GetByCategory(int categoryId) => Ok(await _service.GetByCategoryAsync(categoryId));
    [HttpPost]   public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto) { var c = await _service.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id = c.Id }, c); }
    [HttpPut("{id:int}")] public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] UpdateProductDto dto) { var d = await _service.UpdateAsync(id, dto); return d is null ? NotFound() : Ok(d); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
