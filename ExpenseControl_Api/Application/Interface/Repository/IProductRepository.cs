using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Interface.Repository
{
    public interface IProductRepository
    {

        Task<bool> CreateAsync(Product product);
    }
}
