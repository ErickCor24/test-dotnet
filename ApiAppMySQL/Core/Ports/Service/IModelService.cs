using ApiAppMySQL.Core.Domain.Models;

namespace ApiAppMySQL.Core.Ports.Service
{
    public interface IModelService<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<bool> AddAsync(T entity);

        Task<T> GetVehicleById(int id);
    }
}
