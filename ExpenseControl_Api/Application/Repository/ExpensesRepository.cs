using Dapper;
using ExpenseControl_Api.Application.Interface.Connection;
using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Domain.Entities;
using System.Threading.Tasks;
using System;

namespace ExpenseControl_Api.Application.Repository
{
    public class ExpensesRepository : IExpensesRepository
    {
        private readonly IConnectionFactory _factory;

        public ExpensesRepository(IConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<bool> CreateExpense(Expenses expenses)
        {
            if (expenses == null) throw new ArgumentNullException(nameof(expenses));
            const string sql = @"
                INSERT INTO Expenses (
                    ProductId,
                    UserId,
                    CreationDate,
                    Value
                )
                VALUES (
                    @ProductId,
                    @UserId,
                    @CreationDate,
                    @Value
                );
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var connection = _factory.Create();

            try
            {
                int newId = await connection.ExecuteScalarAsync<int>(sql, expenses);

                expenses.Id = newId;

                return newId > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}