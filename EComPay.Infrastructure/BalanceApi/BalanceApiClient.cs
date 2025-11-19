using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EComPay.Application.Abstractions;
using EComPay.Domain.Aggregates;
using EComPay.Domain.Exceptions;
using EComPay.Infrastructure.BalanceApi.Models;
using Microsoft.Extensions.Logging;

namespace EComPay.Infrastructure.BalanceApi
{
    public class BalanceApiClient : IBalanceApiClient
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _json;
        private readonly ILogger<BalanceApiClient> _log;

        public BalanceApiClient(HttpClient client, ILogger<BalanceApiClient> log)
        {
            _client = client;
            _log = log;

            _json = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        private async Task<T?> PostAsync<T>(string endpoint, object payload)
        {


            var jsonBody = JsonSerializer.Serialize(payload, _json);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            _log.LogInformation("[BalanceAPI] POST {Endpoint} | Payload: {Body}", endpoint, jsonBody);

            var response = await _client.PostAsync(endpoint, content);
            var raw = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _log.LogWarning("[BalanceAPI] POST FAILED {Status} | {Body}", response.StatusCode, raw);
                throw new BusinessRuleException($"Balance API error: {response.StatusCode}");
            }
            try
            {
                return JsonSerializer.Deserialize<T>(raw, _json);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "[BalanceAPI] JSON parse error: {Raw}", raw);
                throw new BusinessRuleException("Invalid response format from Balance API");
            }
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            _log.LogInformation("[BalanceAPI] GET /products");

            var response = await _client.GetAsync("/api/products");
            var raw = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _log.LogWarning("[BalanceAPI] GET FAILED {Status} | {Body}", response.StatusCode, raw);
                throw new BusinessRuleException("Unable to fetch products");
            }

            var result = JsonSerializer.Deserialize<ProductsResponse>(raw, _json);

            if (result?.Success != true || result.Data == null)
                throw new BusinessRuleException("Product list unavailable");

            return result.Data;
        }


        public async Task<bool> PreorderAsync(string orderId, decimal amount)
        {
            var payload = new { orderId, amount };

            var result = await PostAsync<PreorderResponse>("/api/balance/preorder", payload);

            if (result?.Success != true || result.Data?.PreOrder == null)
                throw new PaymentProcessingException("Preorder could not be created");

            _log.LogInformation("[BalanceAPI] PREORDER OK {OrderId}", orderId);
            return true;
        }


        public async Task<bool> CompleteAsync(string orderId)
        {
            var payload = new { orderId };

            var result = await PostAsync<CompleteOrderResponse>("/api/balance/complete", payload);

            if (result?.Success != true || result.Data?.Order == null)
                throw new PaymentProcessingException("Payment finalization failed");

            _log.LogInformation("[BalanceAPI] PAYMENT COMPLETED {OrderId}", orderId);
            return true;
        }
    }
}
