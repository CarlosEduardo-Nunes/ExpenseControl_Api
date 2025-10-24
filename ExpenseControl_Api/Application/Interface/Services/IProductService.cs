using ExpenseControl_Api.Domain.Entities;

namespace ExpenseControl_Api.Application.Interface.Services
{
    public interface IProductService
    {

        Task<bool> CreateAsync(Product product);
    }
}
