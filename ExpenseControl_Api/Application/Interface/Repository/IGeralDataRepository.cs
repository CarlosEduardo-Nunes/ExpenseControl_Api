using ExpenseControl_Api.Domain.Views;

namespace ExpenseControl_Api.Application.Interface.Repository
{
    public interface IGeralDataRepository
    {
        Task<List<GeralData>> GetAllAsync();
    }
}
