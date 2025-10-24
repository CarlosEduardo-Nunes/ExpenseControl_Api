using ExpenseControl_Api.Application.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl_Api.Application.Interface.Services
{
    public interface IAuthService
    {
        Task<LoginResult> Login(string username, string password);
    }
}


