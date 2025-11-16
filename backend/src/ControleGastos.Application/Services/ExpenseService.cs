using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using ControleGastos.Domain.Entities;
using ControleGastos.Domain.Interfaces;

namespace ControleGastos.Application.Services
{
    /// <summary>
    /// Serviço responsável pelo gerenciamento de despesas.
    /// </summary>
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICategoryService _categoryService;

        /// <summary>
        /// Inicializa uma nova instância do serviço de despesas.
        /// </summary>
        /// <param name="expenseRepository">Repositório de despesas a ser utilizado.</param>
        /// <param name="categoryService">Serviço de categorias para validação.</param>
        /// <exception cref="ArgumentNullException">Lançada quando o repositório é nulo.</exception>
        public ExpenseService(IExpenseRepository expenseRepository, ICategoryService categoryService)
        {
            _expenseRepository = expenseRepository ?? throw new ArgumentNullException(nameof(expenseRepository));
            _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
        }

        /// <summary>
        /// Busca uma despesa específica pelo seu ID.
        /// </summary>
        /// <param name="id">ID da despesa a ser buscada.</param>
        /// <returns>DTO da despesa encontrada ou null se não existir.</returns>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao buscar a despesa.</exception>
        public async Task<ExpenseDto> GetExpenseByIdAsync(int id)
        {
            var expense = await _expenseRepository.GetByIdAsync(id);
            return MapToDto(expense);
        }

        /// <summary>
        /// Retorna uma página de despesas do usuário com contagem total para paginação.
        /// </summary>
        public async Task<(IEnumerable<ExpenseDto> Items, int TotalCount)> GetPagedExpensesByUserAsync(string userId, int page, int pageSize, string? sortBy = null, bool ascending = false, string? search = null)
        {
            if (string.IsNullOrEmpty(userId)) throw new ArgumentNullException(nameof(userId));
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var (items, total) = await _expenseRepository.GetPagedByUserAsync(userId, page, pageSize, sortBy, ascending, search);
            var dtos = new List<ExpenseDto>();
            foreach (var e in items)
            {
                dtos.Add(MapToDto(e));
            }

            return (dtos, total);
        }

        /// <summary>
        /// Retorna todas as despesas de um usuário específico.
        /// </summary>
        /// <param name="userId">ID do usuário para buscar as despesas.</param>
        /// <returns>Lista de DTOs das despesas do usuário.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando o userId é nulo ou vazio.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao buscar as despesas.</exception>
        public async Task<IEnumerable<ExpenseDto>> GetAllExpensesByUserAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentNullException(nameof(userId));

            var expenses = await _expenseRepository.GetAllByUserIdAsync(userId);
            var expenseDtos = new List<ExpenseDto>();
            
            foreach (var expense in expenses)
            {
                expenseDtos.Add(MapToDto(expense));
            }

            return expenseDtos;
        }

        /// <summary>
        /// Cria uma nova despesa para um usuário específico.
        /// </summary>
        /// <param name="expenseDto">DTO contendo os dados da despesa a ser criada.</param>
        /// <param name="userId">ID do usuário que está criando a despesa.</param>
        /// <returns>DTO da despesa criada com seu ID atribuído.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando expenseDto ou userId é nulo.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao criar a despesa.</exception>
        public async Task<ControleGastos.Application.Common.Result<ExpenseDto>> CreateExpenseAsync(ExpenseDto expenseDto, string userId)
        {
            var errors = new List<string>();

            if (expenseDto == null)
            {
                errors.Add("Payload da despesa é obrigatório.");
                return ControleGastos.Application.Common.Result<ExpenseDto>.Fail(errors.ToArray());
            }
            if (string.IsNullOrEmpty(userId))
                errors.Add("Usuário inválido.");

            if (string.IsNullOrWhiteSpace(expenseDto.Description))
                errors.Add("Description é obrigatório.");
            if (expenseDto.Amount <= 0)
                errors.Add("Amount deve ser maior que zero.");
            if (expenseDto.Date == default)
                errors.Add("Date é obrigatório e deve ser uma data válida.");
            if (expenseDto.CategoryId <= 0)
                errors.Add("Category é obrigatório.");
            else
            {
                var exists = await _categoryService.ExistsAsync(expenseDto.CategoryId);
                if (!exists) errors.Add("Category informada não existe.");
            }

            if (errors.Count > 0)
                return ControleGastos.Application.Common.Result<ExpenseDto>.Fail(errors.ToArray());

            var expense = MapToEntity(expenseDto, userId);
            expense.CreatedAt = DateTime.UtcNow;

            var result = await _expenseRepository.CreateAsync(expense);
            return ControleGastos.Application.Common.Result<ExpenseDto>.Success(MapToDto(result));
        }

        /// <summary>
        /// Atualiza uma despesa existente.
        /// </summary>
        /// <param name="expenseDto">DTO contendo os dados atualizados da despesa.</param>
        /// <returns>DTO da despesa atualizada.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando expenseDto é nulo.</exception>
        /// <exception cref="KeyNotFoundException">Lançada quando a despesa não é encontrada.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao atualizar a despesa.</exception>
        public async Task<ControleGastos.Application.Common.Result<ExpenseDto>> UpdateExpenseAsync(ExpenseDto expenseDto)
        {
            var errors = new List<string>();
            if (expenseDto == null)
            {
                errors.Add("Payload da despesa é obrigatório.");
                return ControleGastos.Application.Common.Result<ExpenseDto>.Fail(errors.ToArray());
            }

            var existingExpense = await _expenseRepository.GetByIdAsync(expenseDto.Id);
            if (existingExpense == null)
                return ControleGastos.Application.Common.Result<ExpenseDto>.Fail($"Despesa com Id {expenseDto.Id} não encontrada.");

            if (string.IsNullOrWhiteSpace(expenseDto.Description))
                errors.Add("Description é obrigatório.");
            if (expenseDto.Amount <= 0)
                errors.Add("Amount deve ser maior que zero.");
            if (expenseDto.Date == default)
                errors.Add("Date é obrigatório e deve ser uma data válida.");
            if (expenseDto.CategoryId <= 0)
                errors.Add("Category é obrigatório.");
            else
            {
                var exists = await _categoryService.ExistsAsync(expenseDto.CategoryId);
                if (!exists) errors.Add("Category informada não existe.");
            }

            if (errors.Count > 0)
                return ControleGastos.Application.Common.Result<ExpenseDto>.Fail(errors.ToArray());

            var expense = MapToEntity(expenseDto, existingExpense.UserId);
            expense.CreatedAt = existingExpense.CreatedAt;
            expense.UpdatedAt = DateTime.UtcNow;

            var result = await _expenseRepository.UpdateAsync(expense);
            return ControleGastos.Application.Common.Result<ExpenseDto>.Success(MapToDto(result));
        }

        /// <summary>
        /// Remove uma despesa pelo seu ID.
        /// </summary>
        /// <param name="id">ID da despesa a ser removida.</param>
        /// <returns>Task representando a operação assíncrona.</returns>
        /// <exception cref="KeyNotFoundException">Lançada quando a despesa não é encontrada.</exception>
        /// <exception cref="InvalidOperationException">Lançada quando ocorre um erro ao deletar a despesa.</exception>
        public async Task<ControleGastos.Application.Common.Result<bool>> DeleteExpenseAsync(int id)
        {
            var existing = await _expenseRepository.GetByIdAsync(id);
            if (existing == null)
                return ControleGastos.Application.Common.Result<bool>.Fail($"Despesa com Id {id} não encontrada.");

            await _expenseRepository.DeleteAsync(id);
            return ControleGastos.Application.Common.Result<bool>.Success(true);
        }

        /// <summary>
        /// Mapeia uma entidade Expense para seu DTO correspondente.
        /// </summary>
        /// <param name="expense">Entidade a ser mapeada.</param>
        /// <returns>DTO mapeado ou null se a entidade for nula.</returns>
        private ExpenseDto MapToDto(Expense expense)
        {
            return new ExpenseDto
            {
                Id = expense.Id,
                Description = expense.Description,
                Amount = expense.Amount,
                Date = expense.Date,
                CategoryId = expense.CategoryId,
                CategoryName = expense.Category?.Name ?? string.Empty,
                IsPaid = expense.IsPaid,
                IsRecurring = expense.IsRecurring
            };
        }

        private Expense MapToEntity(ExpenseDto dto, string userId)
        {
            return new Expense
            {
                Id = dto.Id,
                Description = dto.Description,
                Amount = dto.Amount,
                Date = dto.Date,
                CategoryId = dto.CategoryId,
                IsPaid = dto.IsPaid,
                IsRecurring = dto.IsRecurring,
                UserId = userId
            };
        }
    }
}