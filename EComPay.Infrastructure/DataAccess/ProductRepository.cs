using System.Collections.Generic;
using System.Threading.Tasks;
using EComPay.Application.Abstractions;
using EComPay.Domain.Aggregates;
using EComPay.Domain.Abstractions;
using Microsoft.Extensions.Logging;

namespace EComPay.Infrastructure.DataAccess
{
    public class ProductRepository : IProductRepository
    {
        private readonly IBalanceApiClient _client;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(IBalanceApiClient client, ILogger<ProductRepository> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            _logger.LogInformation("Requesting product list from Balance API");

            var result = await _client.GetProductsAsync();

            _logger.LogDebug("Product list retrieved. Count: {Count}", result.Count());

            return result;
        }

        public async Task<Product?> GetByIdAsync(string id)
        {
            _logger.LogInformation("Fetching product details. ProductId: {ProductId}", id);

            var all = await _client.GetProductsAsync();

            var match = all.FirstOrDefault(x => x.Id == id);

            if (match == null)
                _logger.LogWarning("Product not found. ProductId: {ProductId}", id);

            return match;
        }
     
    }

}