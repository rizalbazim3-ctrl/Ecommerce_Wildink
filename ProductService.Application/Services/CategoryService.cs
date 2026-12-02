using AutoMapper;
using ProductService.Application.Dtos.Category;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Service;
using ProductService.Application.Mapping;
using ProductService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductService.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _repository;
        public CategoryService(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<List<CategoryResponseDto>> GetCategoriesAsync()
        {
            var categories = await _repository.GetCategoriesAsync();

            if (categories == null || categories.Count == 0)
                return new List<CategoryResponseDto>();
            return _mapper.Map<List<CategoryResponseDto>>(categories);
        }
    }
}
