using System.Collections.Generic;
using System.Threading.Tasks;
using ControleGastos.Domain.Entities;

namespace ControleGastos.Domain.Interfaces
{
    public interface ICategoryRepository
    {
            Task<IEnumerable<Category>> GetAllAsync();
            Task<Category?> GetByIdAsync(int id);
            Task<bool> ExistsAsync(int id);
            Task<Category> AddAsync(Category category);
        Task<Category> UpdateAsync(Category category);
        Task<bool> DeleteAsync(int id);
    }
}
