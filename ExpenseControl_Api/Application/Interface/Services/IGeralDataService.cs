using ExpenseControl_Api.Domain.Views;

namespace ExpenseControl_Api.Application.Interface.Services
{
    public interface IGeralDataService
    {

        Task<List<GeralData>> GetAllAsync();
    }
}
