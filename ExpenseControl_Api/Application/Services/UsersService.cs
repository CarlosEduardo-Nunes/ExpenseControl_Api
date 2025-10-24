using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ExpenseControl_Api.Application.Services
{
    public class UsersService: IUserService
    {
        private readonly IUsersRepository _userRepository;
        private readonly PasswordHasher<Users> _passwordHasher = new();


        public UsersService(IUsersRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<(bool Success, string Message)> Register(Users user)
        {
            var CreateUser = new Users
            {
                UserName = user.UserName,
                Password = _passwordHasher.HashPassword(null!, user.Password),
                CreationDate = DateTime.UtcNow,  
                IsActive = true
            };
            var ok = await _userRepository.CreateAsync(CreateUser);
            return ok ? (true, "User successfully created.") : (false, "Failed to create user.");

        }
    }
}
