using EComPay.Application.Contracts;

namespace EComPay.Application.Abstractions;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(string id);
}