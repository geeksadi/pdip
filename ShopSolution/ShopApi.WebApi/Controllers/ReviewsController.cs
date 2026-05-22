using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;

namespace ShopApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _service;
    public ReviewsController(IReviewService service) => _service = service;

    [HttpGet]    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetAll() => Ok(await _service.GetAllAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<ReviewDto>> GetById(int id) { var d = await _service.GetByIdAsync(id); return d is null ? NotFound() : Ok(d); }
    [HttpGet("product/{productId:int}")] public async Task<ActionResult<IEnumerable<ReviewDto>>> GetByProduct(int productId) => Ok(await _service.GetByProductAsync(productId));
    [HttpPost]   public async Task<ActionResult<ReviewDto>> Create([FromBody] CreateReviewDto dto) { var c = await _service.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id = c.Id }, c); }
    [HttpPut("{id:int}")] public async Task<ActionResult<ReviewDto>> Update(int id, [FromBody] UpdateReviewDto dto) { var d = await _service.UpdateAsync(id, dto); return d is null ? NotFound() : Ok(d); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
