using System;

namespace ControleGastos.Application.DTOs
{
    public class ExpenseDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
        public bool IsRecurring { get; set; }
    }
}