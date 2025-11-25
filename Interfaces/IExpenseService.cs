using Roommanagement.DTOs;
using Roommanagement.Models;

namespace Roommanagement.Interfaces
{
    public interface IExpenseService
    {
        Task<List<ExpenseDTO>> AddRangeAsync(List<ExpenseAddDTO> dtoList);
        Task<List<ExpenseListDTO>> GetAllAsync();
        Task<string> AddAsync(GroceryAddDTO dto);

        Task<List<GroceryListdto>> Getallgrocery();
        Task<string> AddAsynccalculation(List<calculationDTO> calcudtos);
        Task<List<calculation_listdto>> GetAllAsyncfullist();




    }
}
