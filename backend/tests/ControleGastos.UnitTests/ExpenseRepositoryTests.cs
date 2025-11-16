using ControleGastos.Domain.Entities;
using ControleGastos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

using AppDbContext = ControleGastos.Infrastructure.Data.ApplicationDbContext;

namespace ControleGastos.UnitTests
{
    public class ExpenseRepositoryTests
    {
        private readonly AppDbContext _context;
        private readonly ExpenseRepository _repository;

        public ExpenseRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _context = new AppDbContext(options);
            _repository = new ExpenseRepository(_context);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnExpenseWithCategory()
        {
            // Arrange
            var category = new Category { Name = "Test Category" };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var expense = new Expense
            {
                Description = "Test Expense",
                Amount = 100,
                Date = DateTime.Now,
                CategoryId = category.Id
            };
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(expense.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expense.Description, result.Description);
            Assert.NotNull(result.Category);
            Assert.Equal(category.Name, result.Category.Name);
        }

        [Fact]
        public async Task GetAllAsync_ShouldIncludeCategories()
        {
            // Arrange
            var category = new Category { Name = "Test Category" };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var expenses = new[]
            {
                new Expense { Description = "Expense 1", Amount = 100, Date = DateTime.Now, CategoryId = category.Id },
                new Expense { Description = "Expense 2", Amount = 200, Date = DateTime.Now, CategoryId = category.Id }
            };
            _context.Expenses.AddRange(expenses);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.All(result, e => Assert.NotNull(e.Category));
        }

        [Fact]
        public async Task AddAsync_ShouldSetDefaultValues()
        {
            // Arrange
            var category = new Category { Name = "Test Category" };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var expense = new Expense
            {
                Description = "Test Expense",
                Amount = 100,
                Date = DateTime.Now,
                CategoryId = category.Id
            };

            // Act
            await _repository.AddAsync(expense);
            await _context.SaveChangesAsync();

            // Assert
            var savedExpense = await _context.Expenses
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == expense.Id);

            Assert.NotNull(savedExpense);
            Assert.False(savedExpense.IsPaid);
            Assert.False(savedExpense.IsRecurring);
            Assert.NotNull(savedExpense.Category);
        }
    }
}