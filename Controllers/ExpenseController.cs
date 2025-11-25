using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Roommanagement.DTOs;
using Roommanagement.Interfaces;

namespace Roommanagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _service;

        public ExpenseController(IExpenseService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddExpenses([FromBody] List<ExpenseAddDTO> dtoList)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddRangeAsync(dtoList);

            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var expenses = await _service.GetAllAsync();
            return Ok(expenses);
        }


        [HttpPost("Addgrocery")]
        public async Task<IActionResult> Add(GroceryAddDTO dto)
        {
            var message = await _service.AddAsync(dto);
            return Ok(message);
        }

        [HttpGet("Getallgrocery")]
        public async Task<IActionResult> Getallgrocery()
        {
            var grocerylist = await _service.Getallgrocery();
            return Ok(grocerylist);
        }


        [HttpPost("AddCalculation")]
        public async Task<IActionResult> Addcalculation(List<calculationDTO> dtos)
        {
            var message = await _service.AddAsynccalculation(dtos);
            return Ok(message);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllfulllist()
        {
            var result = await _service.GetAllAsyncfullist();
            return Ok(result);
        }

    }
}

