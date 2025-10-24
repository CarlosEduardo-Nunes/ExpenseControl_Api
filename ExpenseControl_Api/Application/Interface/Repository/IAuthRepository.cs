using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Interface.Repository
{
    public interface IAuthRepository
    {
        Task<Users> GetUserByUsername(string username);
    }
}
