using Dapper;
using ExpenseControl_Api.Application.Interface.Connection;
using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Domain.Views;

namespace ExpenseControl_Api.Application.Repository
{
    public class GeralDataRepository: IGeralDataRepository
    {


        private readonly IConnectionFactory _factory;
        public GeralDataRepository(IConnectionFactory factory)
        {
            _factory = factory;
        }


        public async Task<List<GeralData>> GetAllAsync()
        {
            const string sql = "SELECT * FROM dbo.GeralData";
            using var connection = _factory.Create();
            var results = await connection.QueryAsync<GeralData>(sql);
            return results.AsList(); 

        }
    }
}
