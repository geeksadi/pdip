using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;

namespace ShopApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    [HttpGet]    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll() => Ok(await _service.GetAllAsync());
    [HttpGet("{id:int}")] public async Task<ActionResult<OrderDto>> GetById(int id) { var d = await _service.GetByIdAsync(id); return d is null ? NotFound() : Ok(d); }
    [HttpGet("customer/{customerId:int}")] public async Task<ActionResult<IEnumerable<OrderDto>>> GetByCustomer(int customerId) => Ok(await _service.GetByCustomerAsync(customerId));
    [HttpPost]   public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto) { var c = await _service.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id = c.Id }, c); }
    [HttpPut("{id:int}")] public async Task<ActionResult<OrderDto>> Update(int id, [FromBody] UpdateOrderDto dto) { var d = await _service.UpdateAsync(id, dto); return d is null ? NotFound() : Ok(d); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
