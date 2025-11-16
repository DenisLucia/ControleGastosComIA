using ControleGastos.Api;
using ControleGastos.Application.DTOs;
using ControleGastos.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ControleGastos.IntegrationTests
{
    public class ExpensesApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public ExpensesApiTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetCategories_ShouldReturnCategories()
        {
            // Act
            var response = await _client.GetAsync("/api/categories");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var categories = await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDto>>();
            Assert.NotNull(categories);
        }

        [Fact]
        public async Task CreateExpense_WithValidData_ShouldSucceed()
        {
            // Arrange
            var expense = new ExpenseDto
            {
                Description = "Test Expense",
                Amount = 100,
                Date = DateTime.Now,
                CategoryId = 1
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/expenses", expense);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var created = await response.Content.ReadFromJsonAsync<ExpenseDto>();
            Assert.NotNull(created);
            Assert.Equal(expense.Description, created.Description);
        }

        [Fact]
        public async Task CreateExpense_WithInvalidData_ShouldReturnBadRequest()
        {
            // Arrange
            var expense = new ExpenseDto
            {
                Description = "", // Invalid: empty description
                Amount = -100, // Invalid: negative amount
                Date = DateTime.Now
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/expenses", expense);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateExpense_WithValidData_ShouldSucceed()
        {
            // Arrange
            var createExpense = new ExpenseDto
            {
                Description = "Original Expense",
                Amount = 100,
                Date = DateTime.Now,
                CategoryId = 1
            };
            var createResponse = await _client.PostAsJsonAsync("/api/expenses", createExpense);
            var created = await createResponse.Content.ReadFromJsonAsync<ExpenseDto>();

            // Update the expense
            created.Description = "Updated Expense";
            
            // Act
            var updateResponse = await _client.PutAsJsonAsync($"/api/expenses/{created.Id}", created);

            // Assert
            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
            var updated = await updateResponse.Content.ReadFromJsonAsync<ExpenseDto>();
            Assert.NotNull(updated);
            Assert.Equal("Updated Expense", updated.Description);
        }
    }
}