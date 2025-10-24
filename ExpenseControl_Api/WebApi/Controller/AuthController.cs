using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl_Api.WebApi.Controller
{
    [Route("Auth")]
    [ApiController]
    public class AuthController: ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController( IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("login")]

        public async Task<IActionResult> Login(Application.Models.LoginRequest request)
        {
            try
            {
                var result = await _authService.Login(request.Username, request.Password);
                if (!result.Success)
                {
                 
                    return Unauthorized(result.Message);
                }
                return Ok(new LoginResult
                {
                    Success = true,
                    Token = result.Token,
                    ExpiresAt = result.ExpiresAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Ocorreu um erro interno. Tente novamente mais tarde.");
            }
        }
    }
}
