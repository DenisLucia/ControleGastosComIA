using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ControleGastos.Domain.Entities;
using ControleGastos.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Infrastructure.Data
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpenseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await _context.Expenses.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<Expense>> GetAllAsync()
        {
            return await _context.Expenses.Include(e => e.Category).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Expense>> GetAllByUserIdAsync(string userId)
        {
            return await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<Expense>> GetByDateRangeAsync(string userId, DateTime startDate, DateTime endDate)
        {
            return await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.UserId == userId && e.Date >= startDate && e.Date <= endDate)
                .OrderByDescending(e => e.Date)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Expense> Items, int TotalCount)> GetPagedByUserAsync(string userId, int page, int pageSize, string? sortBy = null, bool ascending = false, string? search = null)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.Expenses
                        .Include(e => e.Category)
                        .AsQueryable()
                        .Where(e => e.UserId == userId);

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                query = query.Where(e => (e.Description != null && e.Description.ToLower().Contains(s))
                                       || (e.Category != null && e.Category.Name.ToLower().Contains(s))
                                       || e.Amount.ToString().Contains(s));
            }

            // Ordering
            query = (sortBy ?? "date") switch
            {
                "amount" => (ascending ? query.OrderBy(e => e.Amount) : query.OrderByDescending(e => e.Amount)),
                "description" => (ascending ? query.OrderBy(e => e.Description) : query.OrderByDescending(e => e.Description)),
                "category" => (ascending ? query.OrderBy(e => e.Category!.Name) : query.OrderByDescending(e => e.Category!.Name)),
                _ => (ascending ? query.OrderBy(e => e.Date) : query.OrderByDescending(e => e.Date)),
            };

            var total = await query.CountAsync();

            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return (items, total);
        }

        public async Task<Expense> CreateAsync(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task AddAsync(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
        }

        public async Task<Expense> UpdateAsync(Expense expense)
        {
            // If the context is already tracking an instance with the same key, update that instance's properties
            var tracked = _context.ChangeTracker.Entries<Expense>().FirstOrDefault(e => e.Entity.Id == expense.Id);
            if (tracked != null)
            {
                var existing = tracked.Entity;
                // copy updatable properties
                existing.Description = expense.Description;
                existing.Amount = expense.Amount;
                existing.Date = expense.Date;
                existing.CategoryId = expense.CategoryId;
                existing.IsPaid = expense.IsPaid;
                existing.IsRecurring = expense.IsRecurring;
                existing.UpdatedAt = expense.UpdatedAt;

                _context.Expenses.Update(existing);
                await _context.SaveChangesAsync();
                return existing;
            }

            _context.Entry(expense).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task DeleteAsync(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }
        }
    }
}