using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;

namespace ShopApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    public CustomersController(ICustomerService service) => _service = service;

    [HttpGet]    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll() => Ok(await _service.GetAllAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<CustomerDto>> GetById(int id) { var d = await _service.GetByIdAsync(id); return d is null ? NotFound() : Ok(d); }
    [HttpPost]   public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto) { var c = await _service.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id = c.Id }, c); }
    [HttpPut("{id:int}")] public async Task<ActionResult<CustomerDto>> Update(int id, [FromBody] UpdateCustomerDto dto) { var d = await _service.UpdateAsync(id, dto); return d is null ? NotFound() : Ok(d); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
