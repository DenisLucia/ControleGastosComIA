using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ControleGastos.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        private readonly UserManager<IdentityUser> _userManager;

        public ExpensesController(IExpenseService expenseService, UserManager<IdentityUser> userManager)
        {
            _expenseService = expenseService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? sortBy = null, [FromQuery] bool ascending = false, [FromQuery] string? search = null)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var (items, total) = await _expense_service_wrapper(userId, page, pageSize, sortBy, ascending, search);
            return Ok(new { items, total });
        }

        // simple wrapper to avoid nullable analyzers complaining in method body
        private Task<(IEnumerable<ExpenseDto> Items, int TotalCount)> _expense_service_wrapper(string userId, int page, int pageSize, string? sortBy, bool ascending, string? search)
        {
            return _expenseService.GetPagedExpensesByUserAsync(userId, page, pageSize, sortBy, ascending, search);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var expense = await _expenseService.GetExpenseByIdAsync(id);
            if (expense == null)
                return NotFound();

            return Ok(expense);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExpenseDto expenseDto)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _expenseService.CreateExpenseAsync(expenseDto, userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseDto expenseDto)
        {
            if (id != expenseDto.Id)
                return BadRequest();

            var result = await _expenseService.UpdateExpenseAsync(expenseDto);
            if (!result.IsSuccess)
                return BadRequest(result.Error);

            return Ok(result.Value);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _expenseService.DeleteExpenseAsync(id);
            if (!result.IsSuccess)
                return NotFound(result.Error);

            return NoContent();
        }
    }
}