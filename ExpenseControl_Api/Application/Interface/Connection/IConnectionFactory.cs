using System.Data;

namespace ExpenseControl_Api.Application.Interface.Connection
{
    public interface IConnectionFactory
    {
        IDbConnection Create();
    }
}
