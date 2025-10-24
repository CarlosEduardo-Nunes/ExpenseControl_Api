using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        public  ProductService(IProductRepository repository)
        {
            _repository = repository;   
        }
        public Task<bool> CreateAsync(Product product)
        {
            return _repository.CreateAsync(product);
        }
    }
}
