using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ControleGastos.Domain.Entities;

namespace ControleGastos.Domain.Interfaces
{
    public interface IExpenseRepository
    {
    Task<Expense?> GetByIdAsync(int id);
        Task<IEnumerable<Expense>> GetAllByUserIdAsync(string userId);
        Task<IEnumerable<Expense>> GetAllAsync();
        /// <summary>
        /// Retorna uma página de despesas do usuário com contagem total para paginação.
        /// </summary>
        /// <param name="userId">ID do usuário.</param>
        /// <param name="page">Número da página (1-based).</param>
        /// <param name="pageSize">Tamanho da página.</param>
        /// <param name="sortBy">Campo para ordenação (opcional).</param>
        /// <param name="ascending">Ordenação ascendente se true.</param>
        /// <param name="search">Texto para busca em descrição/categoria (opcional).</param>
        /// <returns>Tupla com coleção de despesas e total de itens.</returns>
    Task<(IEnumerable<Expense> Items, int TotalCount)> GetPagedByUserAsync(string userId, int page, int pageSize, string? sortBy = null, bool ascending = false, string? search = null);
        Task<IEnumerable<Expense>> GetByDateRangeAsync(string userId, DateTime startDate, DateTime endDate);
    Task<Expense> CreateAsync(Expense expense);
    Task<Expense> UpdateAsync(Expense expense);
        Task DeleteAsync(int id);
        Task AddAsync(Expense expense);
    }
}