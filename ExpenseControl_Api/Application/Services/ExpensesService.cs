using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Services
{
    public class ExpensesService: IExpensesService
    {

        private readonly IExpensesRepository _repository;

        public ExpensesService(IExpensesRepository repository)
        {
            _repository = repository;   
        }

       public  Task<bool> CreateExpense(Expenses expenses)
        {
            return _repository.CreateExpense(expenses);
        }
    }
}
