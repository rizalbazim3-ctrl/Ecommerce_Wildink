using OrderService.Application.Dtos.Products;
using OrderService.Application.Exceptions;
using OrderService.Application.Interfaces.ExternalService;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace OrderService.Infrastructure.ExternalService
{
    public class ProductServiceClient : IProductServiceClient
    {
        private readonly HttpClient _httpClient;
        public ProductServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

            public async Task<List<ProductResponseDto>> GetProductsByIdsAsync(List<Guid> productIds)
            {
            try
            {
                if (productIds == null || productIds.Count == 0)
                {
                    return new List<ProductResponseDto>();
                }

                //build the query string
                var query = string.Join("&",
                    productIds.Select(id => $"ids={id}"));

                using var response = await _httpClient.GetAsync(
                    $"api/ProductCart/by-ids?{query}");

                response.EnsureSuccessStatusCode();

                var products = await response.Content.ReadFromJsonAsync<List<ProductResponseDto>>();

                return products ?? new List<ProductResponseDto>();
            }
            catch (HttpRequestException ex) when (
                ex.StatusCode == null || (int)ex.StatusCode >= 500)
            {
                throw new ExternalServiceException(
                    "ProductService is unavailable.", ex);
            }
            catch (TimeoutRejectedException ex)
            {
                throw new ExternalServiceException(
                    "ProductService request timed out.", ex);
            }
            catch (BrokenCircuitException ex)
            {
                throw new ExternalServiceException(
                    "ProductService circuit is open.", ex);
            }
        }
    }
}
