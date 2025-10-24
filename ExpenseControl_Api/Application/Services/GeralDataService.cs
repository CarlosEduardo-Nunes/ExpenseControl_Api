using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Domain.Views;
using System.Linq;

namespace ExpenseControl_Api.Application.Services
{
    public class GeralDataService:IGeralDataService
    {
        private readonly IGeralDataRepository _repository;

        public GeralDataService(IGeralDataRepository repository)
        {
            _repository = repository;   
        }

        public async Task<List<GeralData>> GetAllAsync()
        {
           List< GeralData> allList = await _repository.GetAllAsync();
            var groupedByDay = allList
         .GroupBy(x => x.CreationDateExpense.Date)
         .Select(g => new GeralData
         {
             CreationDateExpense = g.Key,
             Value = g.Sum(x => x.Value),
             UserId = g.First().UserId,
             UserName = g.First().UserName,
             ProductId = g.First().ProductId,
             ProductName = g.First().ProductName
         })
         .OrderBy(x => x.CreationDateExpense)                
         .ToList();
            return groupedByDay;   

        }

    }
}
