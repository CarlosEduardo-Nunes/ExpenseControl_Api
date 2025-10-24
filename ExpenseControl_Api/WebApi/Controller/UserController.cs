using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl_Api.WebApi.Controller
{
    [Route("Users")]
    [ApiController]
    public class UserController:ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService) => _userService = userService;

        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] Users user)
        {
            try
            {
                var (ok, msg) = await _userService.Register(user);
                return ok ? Ok(new { message = msg })
                         : BadRequest(new { message = msg });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
