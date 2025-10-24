using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Interface.Services
{
    public interface IExpensesService
    {
        Task<bool> CreateExpense(Expenses expenses);
    }
}
