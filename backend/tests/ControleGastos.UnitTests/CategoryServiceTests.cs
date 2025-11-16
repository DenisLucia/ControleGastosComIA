using ControleGastos.Application.Services;
using ControleGastos.Domain.Entities;
using ControleGastos.Domain.Interfaces;
using Moq;
using Xunit;

namespace ControleGastos.UnitTests
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockRepository;
        private readonly CategoryService _service;

        public CategoryServiceTests()
        {
            _mockRepository = new Mock<ICategoryRepository>();
            _service = new CategoryService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllCategories_ShouldReturnSuccessResult()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Food" },
                new Category { Id = 2, Name = "Transport" }
            };
            _mockRepository.Setup(r => r.GetAllAsync())
                .ReturnsAsync(categories);

            // Act
            var result = await _service.GetAllCategoriesAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Value.Count());
        }

        [Fact]
        public async Task GetCategoryById_WhenExists_ShouldReturnSuccessResult()
        {
            // Arrange
            var category = new Category { Id = 1, Name = "Food" };
            _mockRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(category);

            // Act
            var result = await _service.GetCategoryByIdAsync(1);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Food", result.Value.Name);
        }

        [Fact]
        public async Task GetCategoryById_WhenNotExists_ShouldReturnFailureResult()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync((Category)null);

            // Act
            var result = await _service.GetCategoryByIdAsync(1);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("Category not found", result.Error);
        }
    }
}