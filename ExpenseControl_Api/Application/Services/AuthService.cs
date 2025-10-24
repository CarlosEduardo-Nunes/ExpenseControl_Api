using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Application.Models;
using ExpenseControl_Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ExpenseControl_Api.Application.Services
{
    public class AuthService:IAuthService
    {
        private readonly IConfiguration _config;
        private readonly PasswordHasher<Users> _passwordHasher;
        private readonly IAuthRepository _authRepository;


        public AuthService(IConfiguration config, IAuthRepository authRepository)
        {
            _config = config;
            _authRepository = authRepository;
            _passwordHasher = new PasswordHasher<Users>();
        }

        public async Task<LoginResult> Login(string username, string password)
        {
            var user = await _authRepository.GetUserByUsername(username);
            if (user == null)
                return LoginResult.CreateFailure("Invalid credentials");

            var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
            if (verifyResult == PasswordVerificationResult.Failed)
                return LoginResult.CreateFailure("Invalid credentials");

            var token = GenerateJwtToken(username, out DateTime expiresAt);
            return LoginResult.CreateSuccess(token, expiresAt);
        }


        private string GenerateJwtToken(string username, out DateTime expiresAt)
        {
            var keyBytes = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
            var securityKey = new SymmetricSecurityKey(keyBytes);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var jti = Guid.NewGuid().ToString("N");
            var now = DateTime.UtcNow;

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, username),
        new Claim(ClaimTypes.Name, username),
        new Claim(JwtRegisteredClaimNames.Jti, jti),
        new Claim(JwtRegisteredClaimNames.Iat, ((DateTimeOffset)now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
    };

            var expiresInMinutes = int.TryParse(_config["Jwt:ExpiresInMinutes"], out var m) ? m : 60;
            expiresAt = now.AddMinutes(expiresInMinutes);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
