using EComPay.Domain.Aggregates;

namespace EComPay.Domain.Abstractions;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(string id);
}