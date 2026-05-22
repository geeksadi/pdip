using ShopApi.Application.DTOs;
namespace ShopApi.Application.Interfaces;

public interface IOrderItemService
{
    Task<IEnumerable<OrderItemDto>> GetByOrderAsync(int orderId);
    Task<OrderItemDto?>             GetByIdAsync(int id);
    Task<OrderItemDto>              CreateAsync(CreateOrderItemDto dto, int orderId);
    Task<OrderItemDto?>             UpdateAsync(int id, UpdateOrderItemDto dto);
    Task<bool>                      DeleteAsync(int id);
}
