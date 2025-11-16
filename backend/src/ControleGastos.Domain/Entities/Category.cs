using System.Collections.Generic;

namespace ControleGastos.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation
        public ICollection<Expense>? Expenses { get; set; }
    }
}
