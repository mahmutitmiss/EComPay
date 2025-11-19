using System.Collections.Generic;
using System.Threading.Tasks;
using EComPay.Domain.Aggregates;

namespace EComPay.Application.Abstractions
{
    public interface IBalanceApiClient
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<bool> PreorderAsync(string orderId, decimal amount);
        Task<bool> CompleteAsync(string orderId);
    }
}