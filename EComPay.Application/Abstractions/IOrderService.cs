using EComPay.Application.Contracts;

namespace EComPay.Application.Abstractions;

public interface IOrderService
{
    Task<OrderDto> OrderAsync(AddOrderDto orderDto);
    Task<OrderDto> CompleteAsync(string orderId);
}