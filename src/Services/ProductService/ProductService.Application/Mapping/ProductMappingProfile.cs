using AutoMapper;
using ProductService.Application.Dtos.Category;
using ProductService.Application.Dtos.Product;
using ProductService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductService.Application.Mapping
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<Product, ProductResponseDto>();
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();

            //admindashboard
            CreateMap<Product, LowBookStockDto>();


            //Category
            CreateMap<Product, CategoryResponseDto>();
        }
    }
}
