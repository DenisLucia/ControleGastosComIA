using System.Collections.Generic;
using System.Threading.Tasks;
using ControleGastos.Application.Common;
using ControleGastos.Application.DTOs;

namespace ControleGastos.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<Result<IEnumerable<CategoryDto>>> GetAllCategoriesAsync();
        Task<Result<CategoryDto>> GetCategoryByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<Result<CategoryDto>> CreateCategoryAsync(CategoryDto dto);
        Task<Result<CategoryDto>> UpdateCategoryAsync(int id, CategoryDto dto);
        Task<Result<bool>> DeleteCategoryAsync(int id);
    }
}
