using OrderService.Application.Dtos.Products;
using OrderService.Application.Interfaces.ExternalService;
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
                if(productIds == null || productIds.Count == 0)
                {
                    return new List<ProductResponseDto>();
                }

                //build the query string
                var query = string.Join("&",
                    productIds.Select(id => $"ids={id}"));

                var response = await _httpClient.GetAsync(
                    $"api/ProductCart/by-ids?{query}");

                response.EnsureSuccessStatusCode();

                var products = await response.Content.ReadFromJsonAsync<List<ProductResponseDto>>();

                return products ?? new List<ProductResponseDto>();
            }
    }
}
