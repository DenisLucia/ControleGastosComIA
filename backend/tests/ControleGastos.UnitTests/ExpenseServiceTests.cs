using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Moq;
using ControleGastos.Application.Services;
using ControleGastos.Domain.Interfaces;
using ControleGastos.Domain.Entities;
using System.Linq;
using ControleGastos.Application.DTOs;

namespace ControleGastos.UnitTests
{
    public class ExpenseServiceTests
    {
        [Fact]
        public async Task GetPagedExpensesByUserAsync_ReturnsPagedResult()
        {
            // Arrange
            var mockRepo = new Mock<IExpenseRepository>();
            var expenses = new List<Expense>
            {
                new Expense { Id = 1, Description = "A", Amount = 10, UserId = "user1", Date = System.DateTime.UtcNow },
                new Expense { Id = 2, Description = "B", Amount = 20, UserId = "user1", Date = System.DateTime.UtcNow }
            };

            mockRepo.Setup(r => r.GetPagedByUserAsync("user1", 1, 10, null, false, null))
                    .ReturnsAsync((expenses.AsEnumerable(), expenses.Count));

            var mockCategoryService = new Mock<ControleGastos.Application.Interfaces.ICategoryService>();
            mockCategoryService.Setup(c => c.ExistsAsync(It.IsAny<int>())).ReturnsAsync(true);

            var service = new ExpenseService(mockRepo.Object, mockCategoryService.Object);

            // Act
            var (items, total) = await service.GetPagedExpensesByUserAsync("user1", 1, 10);

            // Assert
            Assert.Equal(2, total);
            Assert.Equal(2, items.Count());
            Assert.Contains(items, i => i.Description == "A");
        }

        [Fact]
        public async Task CreateExpenseAsync_ReturnsValidationErrors_WhenMissingFields()
        {
            // Arrange
            var mockRepo = new Mock<IExpenseRepository>();
            var mockCategoryService = new Mock<ControleGastos.Application.Interfaces.ICategoryService>();
            mockCategoryService.Setup(c => c.ExistsAsync(It.IsAny<int>())).ReturnsAsync(false);

            var service = new ExpenseService(mockRepo.Object, mockCategoryService.Object);

            var dto = new ExpenseDto { Description = "", Amount = 0, Date = default, CategoryId = 0 };

            // Act
            var result = await service.CreateExpenseAsync(dto, "user1");

            // Assert
            Assert.False(result.IsSuccess);
            Assert.NotEmpty(result.Errors);
        }
    }
}
