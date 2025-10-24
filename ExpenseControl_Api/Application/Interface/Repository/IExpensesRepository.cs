using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Interface.Repository
{
    public interface IExpensesRepository
    {
        Task<bool> CreateExpense(Expenses expenses);

    }
}
