using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Interface.Repository
{
    public interface IUsersRepository
    {
        Task<bool> CreateAsync(Users u);
    }
}
