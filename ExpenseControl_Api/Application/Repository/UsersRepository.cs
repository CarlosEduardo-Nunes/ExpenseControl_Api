using Dapper;
using ExpenseControl_Api.Application.Interface.Connection;
using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Repository
{
    public class UsersRepository:IUsersRepository
    {

        private readonly IConnectionFactory _factory;
        public UsersRepository(IConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<bool> CreateAsync(Users user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            const string sql = @"
        INSERT INTO dbo.Users(
            [UserName], 
            [Password],
            [CreationDate], 
            [IsActive]      
        )
        VALUES (
            @UserName, 
            @Password, 
            @CreationDate, 
            @IsActive
        );
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = _factory.Create();

            try
            {
                int newId = await conn.ExecuteScalarAsync<int>(sql, user);
                user.Id = newId;
                return newId > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao criar usuário: {ex.Message}");
                return false;
            }
        }


    }
}
