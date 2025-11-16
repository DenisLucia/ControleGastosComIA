using System;

namespace ControleGastos.Domain.Entities
{
    public class Expense
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        // Category relation: user chooses an existing category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    public bool IsPaid { get; set; } = false;
    public bool IsRecurring { get; set; } = false;
    public string UserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}