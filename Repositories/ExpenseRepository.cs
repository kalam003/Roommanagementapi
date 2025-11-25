using Microsoft.EntityFrameworkCore;
using Roommanagement.DTOs;
using Roommanagement.Interfaces;
using Roommanagement.Models;
using YourProject.Data;

namespace Roommanagement.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {

        private readonly AppDbContext _context;

        public ExpenseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Expense>> AddRangeAsync(List<Expense> expenses)
        {
            await _context.Tbl_Houseexpense.AddRangeAsync(expenses);
            await _context.SaveChangesAsync();
            return expenses;
        }

        public async Task<List<ExpenseListDTO>> GetAllAsync()
        {
            return await _context.Tbl_Houseexpense
                .Select(x => new ExpenseListDTO
                {
                    expense_id = x.expense_id,
                    expense_type = x.expense_type,
                    expense_amount = x.expense_amount
                })
                .ToListAsync();
        }

        public async Task AddAsync(Grocery grocery)
        {
            _context.Add(grocery);
            await _context.SaveChangesAsync();
        }

        public async  Task<List<GroceryListdto>> Getallgrocerylist()
        {
            return await _context.tbl_grocery
                           .Select(x => new GroceryListdto
                           {
                               total_grocery = x.total_grocery,
                               divided_by = x.divided_by,
                           })
                           .ToListAsync();
        }

        public async Task AddRangeAsync(List<Calculation> calculations)
        {
            _context.AddRange(calculations);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Calculation>> GetAllAsyncfullist()
        {
            return await _context.Tbl_Calculation.ToListAsync();
        }


    }
}
