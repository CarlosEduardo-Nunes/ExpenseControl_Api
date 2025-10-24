using Dapper;
using ExpenseControl_Api.Application.Interface.Connection;
using ExpenseControl_Api.Domain.Entities;
using System.Data;

namespace ExpenseControl_Api.Application.Repository
{
    public class AuthRepository
    {
        private readonly IConnectionFactory _factory;
        public AuthRepository(IConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<Users> GetUserByUsername(string username)
        {
            const string sql = @"
                SELECT 
                    [Id], 
                    [UserName], 
                    [Password], 
                    [CreationDate], 
                    [IsActive] 
                FROM 
                    dbo.Users 
                WHERE 
                    UserName = @UserName";
            using var connection = _factory.Create();
            var user = await connection.QuerySingleOrDefaultAsync<Users>(
                sql,
                new { UserName = username }
            );
            return user;
        }
    }
}
