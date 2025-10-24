using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Interface.Services
{
    public interface IUserService
    {
        Task<(bool Success, string Message)> Register(Users user);

    }
}
