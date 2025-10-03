using ApiAppMySQL.Core.Domain.Exceptions;
using ApiAppMySQL.Core.Domain.Models;
using ApiAppMySQL.Core.Ports.Repository;
using ApiAppMySQL.Core.Ports.Service;

namespace ApiAppMySQL.Core.Services
{
    public class VechicleService : IModelService<Vehicle>
    {

        private readonly IRepository<Vehicle> _repository;

        public VechicleService(IRepository<Vehicle> repository)
        {
            _repository = repository;
        }

        public async Task<bool> AddAsync(Vehicle entity)
        {
            try
            {
                entity.Id = 0;
                await _repository.AddAsync(entity);
                return true;
            }
            catch (AddEntityException)
            {
                throw new AddEntityException("Error adding vehicle :(");
            }
        }

        public async Task<IEnumerable<Vehicle>> GetAllAsync()
        {
            try 
            {
                return await _repository.GetAsync();

            } catch (EmptyGetException)
            {
                throw new EmptyGetException();
            }
        }

        public async Task<Vehicle> GetVehicleById(int id)
        {
            try
            {
                return await _repository.GetByIdAsync(id);
            }
            catch (EmptyGetException)
            {
                throw new EmptyGetException("Error getting vehicle by id");

            } catch (InternalServerException ex)
            {
                throw new InternalServerException(ex.Message);
            }
        }
    }
}
