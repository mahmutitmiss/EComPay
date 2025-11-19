using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EComPay.Application.Contracts;
using EComPay.Application.Abstractions;
using EComPay.Domain.Enums;
using EComPay.Domain.Exceptions;
using EComPay.Domain.Abstractions;
using Microsoft.Extensions.Logging;
using EComPay.Domain.Aggregates;
using EComPay.Application.Extensions;

namespace EComPay.Application.UseCases
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductService _productService;
        private readonly IBalanceApiClient _balanceApi;
        private readonly ILogger<OrderService> _log;

        public OrderService(
            IOrderRepository orderRepo,
            IProductService productService,
            IBalanceApiClient balanceApi,
            ILogger<OrderService> log)
        {
            _orderRepo = orderRepo;
            _productService = productService;
            _balanceApi = balanceApi;
            _log = log;
        }

        public async Task<OrderDto> OrderAsync(AddOrderDto model)
        {
            _log.LogInformation("[Orders] Create request for buyer {Buyer}", model.BuyerId);

            var items = new List<Item>();
            decimal orderTotal = 0;

            foreach (var reqItem in model.Items)
            {
                var product = await _productService.GetProductByIdAsync(reqItem.ProductId);

                if (product == null)
                {
                    _log.LogWarning("[Orders] Product not found {ProductId}", reqItem.ProductId);
                    throw new BusinessRuleException($"Product '{reqItem.ProductId}' not found");
                }

                if (product.Stock < reqItem.Quantity)
                {
                    _log.LogWarning("[Orders] Stock insufficient {ProductId} Req:{Req} Avail:{Avail}",
                        product.Id, reqItem.Quantity, product.Stock);

                    throw new StockShortageException(product.Id, reqItem.Quantity, product.Stock);
                }

                items.Add(new Item
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = reqItem.Quantity,
                    UnitPrice = product.Price
                });

                orderTotal += reqItem.Quantity * product.Price;
            }

            var newOrderId = Guid.NewGuid().ToString();


            _log.LogInformation("[Orders] Reserving balance for Order {Order} Amount:{Amount}", newOrderId, orderTotal);

            var preorderOk = await _balanceApi.PreorderAsync(newOrderId, orderTotal);

            if (!preorderOk)
            {
                _log.LogWarning("[Orders] Preorder failed for Order {Order}", newOrderId);
                throw new PaymentProcessingException("Unable to reserve customer balance");
            }


            var order = new Order
            {
                Id = newOrderId,
                BuyerId = model.BuyerId,
                Items = items,
                TotalAmount = orderTotal,
                Status = EnumOrderStatus.Reserved,
                CreatedAt = DateTime.UtcNow
            };

            await _orderRepo.CreateAsync(order);

            _log.LogInformation("[Orders] Order created successfully {Order}", newOrderId);

            return order.ToMapper();
        }


        public async Task<OrderDto> CompleteAsync(string orderId)
        {
            _log.LogInformation("[Orders] Completing Order {Order}", orderId);

            var order = await _orderRepo.GetByIdAsync(orderId);

            if (order == null)
            {
                _log.LogWarning("[Orders] Order not found {Order}", orderId);
                throw new BusinessRuleException($"Order '{orderId}' not found");
            }

            if (order.Status != EnumOrderStatus.Reserved)
            {
                _log.LogWarning("[Orders] Order {Order} cannot be completed - status {Status}", orderId, order.Status);
                throw new BusinessRuleException($"Order '{orderId}' is not in a reservable state");
            }


            try
            {
                var ok = await _balanceApi.CompleteAsync(orderId);

                if (!ok)
                {
                    _log.LogWarning("[Orders] Payment finalize failed {Order}", orderId);

                    order.Status = EnumOrderStatus.Failed;
                    await _orderRepo.UpdateAsync(order);

                    throw new PaymentProcessingException("Payment could not be finalized");
                }

                order.Status = EnumOrderStatus.Completed;
                order.CompletedAt = DateTime.UtcNow;

                await _orderRepo.UpdateAsync(order);

                _log.LogInformation("[Orders] Order {Order} completed successfully", orderId);

                return order.ToMapper();
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "[Orders] Error during completion for Order {Order}", orderId);

                order.Status = EnumOrderStatus.Failed;
                await _orderRepo.UpdateAsync(order);

                throw new PaymentProcessingException($"Order completion failed: {ex.Message}");
            }
        }

    }
}
