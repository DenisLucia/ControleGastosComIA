using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ControleGastos.Application.Interfaces;
using ControleGastos.Application.Common;
using ControleGastos.Application.DTOs;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _categoryService.GetAllCategoriesAsync();
            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(result.Error);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);
            if (result.IsSuccess)
                return Ok(result.Value);

            return NotFound(result.Error);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {
            var result = await _categoryService.CreateCategoryAsync(dto);
            if (result.IsSuccess)
                return CreatedAtAction(nameof(GetCategory), new { id = result.Value!.Id }, result.Value);

            return BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDto dto)
        {
            var result = await _categoryService.UpdateCategoryAsync(id, dto);
            if (result.IsSuccess)
                return Ok(result.Value);

            if (result.Error == "Category not found") return NotFound(result.Error);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);
            if (result.IsSuccess)
                return NoContent();

            if (result.Error == "Category not found") return NotFound(result.Error);
            return BadRequest(result.Error);
        }
    }
}
