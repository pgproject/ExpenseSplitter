using ExpenseSplitter.Application.Interfaces;
using ExpenseSplitter.Domain.Entities;
using ExpenseSplitter.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseSplitter.Infrastructure.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext _dbContext;

        public ExpenseRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Expense expense)
        {
            await _dbContext.Expenses.AddAsync(expense);
        }

        public Task DeleteAsync(Expense expense)
        {
            _dbContext.Expenses.Remove(expense);
            return Task.CompletedTask;
        }

        public Task<List<Expense>> FindAllAddedByUser(Guid userId)
        {
            return _dbContext.Expenses
                .Where(x => x.UserIdAdded == userId)
                .ToListAsync();
        }

        public Task<List<Expense>> FindAllForGroup(Guid groupId)
        {
            return _dbContext.Expenses
                .Include(x => x.ExpenseAllocations)
                .Where(x => x.ExpenseAllocations.Any(a => a.GroupId == groupId))
                .ToListAsync();
        }

        public Task<Expense?> FindByIdAsync(Guid id)
        {
            return _dbContext.Expenses
                .Include(x => x.ExpenseAllocations)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public Task<List<Expense>> FindByNameAsync(string name)
        {
            return _dbContext.Expenses
                .Where(x => EF.Functions.ILike(x.Name, $"%{name}%"))
                .ToListAsync();
        }

        public Task SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }

        public Task UpdateAsync(Expense expense)
        {
            _dbContext.Expenses.Update(expense);
            return Task.CompletedTask;
        }

        public Task<List<Expense>> FindAllForUserAsync(Guid userId)
        {
                return _dbContext.Expenses
            .Include(x => x.ExpenseAllocations)
            .Where(x => x.UserIdAdded == userId)
            .OrderByDescending(x => x.Date)
            .Take(10)
            .ToListAsync();
        }
    }
}
