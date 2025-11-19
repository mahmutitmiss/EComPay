using EComPay.Application.Contracts;
using EComPay.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EComPay.Application.Extensions
{
    public static class OrderMappingExtensions
    {
        public static OrderDto ToMapper(this Order o)
        {
            return new OrderDto
            {
                Id = o.Id,
                BuyerId = o.BuyerId,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                CompletedAt = o.CompletedAt
            };
        }
    }
}
