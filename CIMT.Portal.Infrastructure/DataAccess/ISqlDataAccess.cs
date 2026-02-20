using System.Data;

namespace CIMT.Portal.Infrastructure.DataAccess
{
    public interface ISqlDataAccess
    {
        Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, object? parameters = null);
        Task<T> QueryFirstAsync<T>(string storedProcedure, object? parameters = null);
        Task<int> ExecuteAsync(string storedProcedure, object? parameters = null);
    }
}