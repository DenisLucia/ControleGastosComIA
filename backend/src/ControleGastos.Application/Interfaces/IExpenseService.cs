using System.Collections.Generic;
using System.Threading.Tasks;
using ControleGastos.Application.DTOs;

namespace ControleGastos.Application.Interfaces
{
    /// <summary>
    /// Interface que define as operações disponíveis para o serviço de despesas.
    /// </summary>
    public interface IExpenseService
    {
        /// <summary>
        /// Busca uma despesa específica pelo seu ID.
        /// </summary>
        /// <param name="id">ID da despesa a ser buscada.</param>
        /// <returns>DTO da despesa encontrada ou null se não existir.</returns>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao buscar a despesa.</exception>
        Task<ExpenseDto> GetExpenseByIdAsync(int id);

        /// <summary>
        /// Retorna todas as despesas de um usuário específico.
        /// </summary>
        /// <param name="userId">ID do usuário para buscar as despesas.</param>
        /// <returns>Lista de DTOs das despesas do usuário.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando o userId é nulo ou vazio.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao buscar as despesas.</exception>
        Task<IEnumerable<ExpenseDto>> GetAllExpensesByUserAsync(string userId);
    /// <summary>
    /// Retorna uma página de despesas do usuário com contagem total para paginação.
    /// </summary>
    /// <param name="userId">ID do usuário.</param>
    /// <param name="page">Número da página (1-based).</param>
    /// <param name="pageSize">Tamanho da página.</param>
    /// <param name="sortBy">Campo para ordenação (opcional).</param>
    /// <param name="ascending">Ordenação ascendente se true.</param>
    /// <param name="search">Texto para busca (opcional).</param>
    /// <returns>Tupla com itens e contagem total.</returns>
    Task<(IEnumerable<ExpenseDto> Items, int TotalCount)> GetPagedExpensesByUserAsync(string userId, int page, int pageSize, string? sortBy = null, bool ascending = false, string? search = null);

        /// <summary>
        /// Cria uma nova despesa para um usuário específico.
        /// </summary>
        /// <param name="expenseDto">DTO contendo os dados da despesa a ser criada.</param>
        /// <param name="userId">ID do usuário que está criando a despesa.</param>
        /// <returns>DTO da despesa criada com seu ID atribuído.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando expenseDto ou userId é nulo.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao criar a despesa.</exception>
    Task<ControleGastos.Application.Common.Result<ExpenseDto>> CreateExpenseAsync(ExpenseDto expenseDto, string userId);

        /// <summary>
        /// Atualiza uma despesa existente.
        /// </summary>
        /// <param name="expenseDto">DTO contendo os dados atualizados da despesa.</param>
        /// <returns>DTO da despesa atualizada.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando expenseDto é nulo.</exception>
        /// <exception cref="KeyNotFoundException">Lançada quando a despesa não é encontrada.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao atualizar a despesa.</exception>
    Task<ControleGastos.Application.Common.Result<ExpenseDto>> UpdateExpenseAsync(ExpenseDto expenseDto);

        /// <summary>
        /// Remove uma despesa pelo seu ID.
        /// </summary>
        /// <param name="id">ID da despesa a ser removida.</param>
        /// <returns>Task representando a operação assíncrona.</returns>
        /// <exception cref="KeyNotFoundException">Lançada quando a despesa não é encontrada.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao deletar a despesa.</exception>
        Task<ControleGastos.Application.Common.Result<bool>> DeleteExpenseAsync(int id);
    }
}