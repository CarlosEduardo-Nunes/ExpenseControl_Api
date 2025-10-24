using Dapper;
using ExpenseControl_Api.Application.Interface.Connection;
using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly IConnectionFactory _factory;
        public ProductRepository(IConnectionFactory factory) => _factory = factory;

        public async Task<bool> CreateAsync(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            if (string.IsNullOrWhiteSpace(product.ProductName))
                throw new ArgumentException("ProductName é obrigatório.", nameof(product));

            const string sql = @"
                INSERT INTO dbo.Products (ProductName, UserId)
                VALUES (@ProductName, @UserId);";

            using var conn = _factory.Create();
            var rows = await conn.ExecuteAsync(sql, new { product.ProductName, product.UserId });

            return rows > 0; 
        }
    }
}
