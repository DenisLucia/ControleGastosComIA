using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ControleGastos.Application.Common;
using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using ControleGastos.Domain.Entities;
using ControleGastos.Domain.Interfaces;

namespace ControleGastos.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<CategoryDto>> CreateCategoryAsync(CategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Name))
                return Result<CategoryDto>.Failure("Category name is required");

            var category = new Category { Name = dto.Name };
            var created = await _categoryRepository.AddAsync(category);

            var createdDto = new CategoryDto { Id = created.Id, Name = created.Name };
            return Result<CategoryDto>.Success(createdDto);
        }

        public async Task<Result<CategoryDto>> UpdateCategoryAsync(int id, CategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.Name))
                return Result<CategoryDto>.Failure("Category name is required");

            var existing = await _categoryRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<CategoryDto>.Failure("Category not found");

            existing.Name = dto.Name;
            var updated = await _categoryRepository.UpdateAsync(existing);

            var updatedDto = new CategoryDto { Id = updated.Id, Name = updated.Name };
            return Result<CategoryDto>.Success(updatedDto);
        }

        public async Task<Result<bool>> DeleteCategoryAsync(int id)
        {
            var exists = await _categoryRepository.ExistsAsync(id);
            if (!exists) return Result<bool>.Failure("Category not found");

            var deleted = await _categoryRepository.DeleteAsync(id);
            return deleted ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to delete category");
        }

        public async Task<Result<IEnumerable<CategoryDto>>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var dtos = categories.Select(c => new CategoryDto { Id = c.Id, Name = c.Name });
            return Result<IEnumerable<CategoryDto>>.Success(dtos);
        }

        public async Task<Result<CategoryDto>> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return Result<CategoryDto>.Failure("Category not found");

            var dto = new CategoryDto { Id = category.Id, Name = category.Name };
            return Result<CategoryDto>.Success(dto);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _categoryRepository.ExistsAsync(id);
        }
    }
}
