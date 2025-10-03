using ApiAppMySQL.Core.Domain.Exceptions;
using ApiAppMySQL.Core.Domain.Models;
using ApiAppMySQL.Core.Ports.Repository;
using ApiAppMySQL.Core.Ports.Service;
using ApiAppMySQL.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ApiAppMySQL.Adapters.output
{
    public class UserRepository : IUserAuthRepository
    {

        private readonly MyDBContext _context;

        public UserRepository(MyDBContext context)
        {
            _context = context;
        }

        public async Task<User> FindUser(string username, string password)
        {
            try
            {
                var user = await _context.Users
                    .Where(u => u.Email == username && u.Password == password)
                    .FirstOrDefaultAsync();

                if (user == null) throw new EmptyGetException("Dont user found");
                return user;

            } catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

    }
}
