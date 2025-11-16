using ControleGastos.Api.Controllers;
using ControleGastos.Application.Common;
using ControleGastos.Application.DTOs;
using ControleGastos.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ControleGastos.UnitTests
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoryService> _mockService;
        private readonly CategoriesController _controller;

        public CategoriesControllerTests()
        {
            _mockService = new Mock<ICategoryService>();
            _controller = new CategoriesController(_mockService.Object);
        }

        [Fact]
        public async Task GetCategories_WhenSuccessful_ShouldReturnOkResult()
        {
            // Arrange
            var categories = new List<CategoryDto>
            {
                new CategoryDto { Id = 1, Name = "Food" },
                new CategoryDto { Id = 2, Name = "Transport" }
            };
            _mockService.Setup(s => s.GetAllCategoriesAsync())
                .ReturnsAsync(Result<IEnumerable<CategoryDto>>.Success(categories));

            // Act
            var result = await _controller.GetCategories();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedCategories = Assert.IsAssignableFrom<IEnumerable<CategoryDto>>(okResult.Value);
            Assert.Equal(2, returnedCategories.Count());
        }

        [Fact]
        public async Task GetCategories_WhenError_ShouldReturnBadRequest()
        {
            // Arrange
            _mockService.Setup(s => s.GetAllCategoriesAsync())
                .ReturnsAsync(Result<IEnumerable<CategoryDto>>.Failure("Error occurred"));

            // Act
            var result = await _controller.GetCategories();

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Error occurred", badRequestResult.Value);
        }

        [Fact]
        public async Task GetCategoryById_WhenFound_ShouldReturnOkResult()
        {
            // Arrange
            var category = new CategoryDto { Id = 1, Name = "Food" };
            _mockService.Setup(s => s.GetCategoryByIdAsync(1))
                .ReturnsAsync(Result<CategoryDto>.Success(category));

            // Act
            var result = await _controller.GetCategory(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedCategory = Assert.IsType<CategoryDto>(okResult.Value);
            Assert.Equal("Food", returnedCategory.Name);
        }
    }
}