using System.ComponentModel.DataAnnotations;

namespace EComPay.Application.Contracts;

public class OrderItemRequestDto
{
    public string ProductId { get; set; }

    public int Quantity { get; set; }
}