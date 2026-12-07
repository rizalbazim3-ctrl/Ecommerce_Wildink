using OrderService.Application.Dtos;
using OrderService.Application.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Interfaces.ExternalService
{
    public interface IProductServiceClient
    {
        Task<List<ProductResponseDto>> GetProductsByIdsAsync(List<Guid> ProductIds);
    }
}
