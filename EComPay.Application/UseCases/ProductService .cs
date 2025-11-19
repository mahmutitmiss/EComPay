using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EComPay.Application.Contracts;
using EComPay.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace EComPay.Application.UseCases
{
    public class ProductService : IProductService
    {
        private readonly IBalanceApiClient _balanceManagement;
        private readonly ILogger<ProductService> _log;

        public ProductService(
            IBalanceApiClient balanceManagement,
            ILogger<ProductService> log)
        {
            _balanceManagement = balanceManagement;
            _log = log;
        }

        /// <summary>
        /// Returns all products retrieved from the external balance management API.
        /// </summary>
        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            _log.LogInformation("[ProductService] Fetching product list");

            var productList = await _balanceManagement.GetProductsAsync();

            if (productList == null)
            {
                _log.LogWarning("[ProductService] External product list returned null");
                return Enumerable.Empty<ProductDto>();
            }

            return productList.Select(ToDto);
        }

        /// <summary>
        /// Returns a product by its identifier.
        /// </summary>
        public async Task<ProductDto?> GetProductByIdAsync(string productId)
        {
            _log.LogInformation("[ProductService] Fetching product by id {Id}", productId);

            var productList = await _balanceManagement.GetProductsAsync();

            var match = productList?.FirstOrDefault(p => p.Id == productId);

            if (match == null)
            {
                _log.LogWarning("[ProductService] Product {Id} not found", productId);
                return null;
            }

            return ToDto(match);
        }

        /// <summary>
        /// Local mapper from domain entity → DTO
        /// </summary>
        private static ProductDto ToDto(EComPay.Domain.Aggregates.Product p)
        {
            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Currency = p.Currency,
                Category = p.Category,
                Stock = p.Stock
            };
        }
    }
}
