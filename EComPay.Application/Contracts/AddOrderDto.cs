
namespace EComPay.Application.Contracts;

public class AddOrderDto
{
    public string BuyerId { get; set; }

    public List<OrderItemRequestDto> Items { get; set; } 
}