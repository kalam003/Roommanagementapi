using Roommanagement.DTOs;
using Roommanagement.Models;

namespace Roommanagement.Interfaces
{
    public interface IExpenseRepository
    {
        Task<List<Expense>> AddRangeAsync(List<Expense> expenses);
        Task<List<ExpenseListDTO>> GetAllAsync();
        Task AddAsync(Grocery grocery);
        Task<List<GroceryListdto>> Getallgrocerylist();
        Task AddRangeAsync(List<Calculation> calculations);
        Task<List<Calculation>> GetAllAsyncfullist();



    }
}
