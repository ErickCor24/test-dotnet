using ApiAppMySQL.Core.Domain.Exceptions;
using ApiAppMySQL.Core.Domain.Models;
using ApiAppMySQL.Core.Ports.Repository;
using ApiAppMySQL.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ApiAppMySQL.Adapters.output
{
    public class VehicleRepository : IRepository<Vehicle>
    {

        private readonly MyDBContext _context;

        public VehicleRepository(MyDBContext context)
        {
            _context = context;
        }

        public async Task<bool> AddAsync(Vehicle entity)
        {
            try
            {
                await _context.Vehicles.AddAsync(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                throw new AddEntityException("Error adding vehicle, repository error");
            }
        }
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Vehicle>> GetAsync()
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            if (vehicles.Count == 0) throw new EmptyGetException("No vehicles found");
            return vehicles;
        }

        public async Task<Vehicle> GetByIdAsync(int id)
        {
            try{
                var vehicle = await _context.Vehicles.FindAsync(id);
                //var vehicle = await _context.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
                if (vehicle == null) throw new EmptyGetException("Vehicle not found");
                return vehicle;
            } catch (InvalidOperationException)
            {
                throw new InternalServerException("Fatal error has ocurred in server");
            }
        }

        public Task<Vehicle> UpdateAsync(Vehicle entity)
        {
            throw new NotImplementedException();
        }
    }
}
