using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace ExpenseControl_Api.WebApi.Controller
{
    [Route("Expenses")]
    [ApiController]
    public class ExpensesController:ControllerBase
    {
        private readonly IExpensesService _service;

        public ExpensesController( IExpensesService service)
        {
            _service = service;
        }


        [HttpPost("CreateExp")]

        public async Task<IActionResult> CreateExpenses(Expenses expenses)
        {
            try
            {
                var createExpenses = await _service.CreateExpense(expenses);
                return Ok(createExpenses);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);  
            }
        }


    }
}
