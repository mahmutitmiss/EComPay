using EComPay.Domain.Enums;

namespace EComPay.Domain.Aggregates;

public class Order
{
    public string Id { get; set; } 
    public List<Item> Items { get; set; } = new List<Item>();
    public decimal TotalAmount { get; set; }
    public string BuyerId { get; set; } 
    public EnumOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}