using Roommanagement.DTOs;
using Roommanagement.Interfaces;
using Roommanagement.Models;

namespace Roommanagement.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repo;

        public ExpenseService(IExpenseRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ExpenseDTO>> AddRangeAsync(List<ExpenseAddDTO> dtoList)
        {
            var expenses = dtoList.Select(dto => new Expense
            {
                expense_type = dto.expense_type,
                expense_amount = dto.expense_amount
            }).ToList();

            var createdList = await _repo.AddRangeAsync(expenses);

            return createdList.Select(expense => new ExpenseDTO
            {
                expense_id = expense.expense_id,
                expense_type = expense.expense_type,
                expense_amount = expense.expense_amount
            }).ToList();
        }

        public async Task<List<ExpenseListDTO>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }
        public async Task<string> AddAsync(GroceryAddDTO dto)
        {
            var grocery = new Grocery
            {
                divided_by = dto.divided_by,
                total_grocery = dto.total_grocery,
                created_by = dto.created_by,
                created_date = DateTime.Now
            };

            await _repo.AddAsync(grocery);

            return "Saved Successfully";
        }

        public async Task<List<GroceryListdto>> Getallgrocery()
        {
            return await _repo.Getallgrocerylist();
        }



        public async Task<string> AddAsynccalculation(List<calculationDTO> calcudtos)
        {
            var calculations = calcudtos.Select(dto => new Calculation
            {
                Roommate = dto.Roommate,
                Baserent = dto.Baserent,
                groceryamt = dto.groceryamt,
                groceryperhead = dto.groceryperhead,
                reduction = dto.reduction,
                pending = dto.pending,
                totalrent = dto.totalrent
            }).ToList();

            await _repo.AddRangeAsync(calculations);
            return "Calculations added successfully";
        }

        public async Task<List<calculation_listdto>> GetAllAsyncfullist()
        {
            var data = await _repo.GetAllAsyncfullist();
            return data.Select(x => new calculation_listdto
            {
                calculate_id = x.calculate_id,
                Roommate = x.Roommate,
                Baserent = x.Baserent,
                groceryamt = x.groceryamt,
                groceryperhead = x.groceryperhead,
                reduction = x.reduction,
                pending = x.pending,
                totalrent = x.totalrent
            }).ToList();
        }

       
    }
}
