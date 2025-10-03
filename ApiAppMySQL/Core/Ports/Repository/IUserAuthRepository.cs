using ApiAppMySQL.Core.Domain.Models;

namespace ApiAppMySQL.Core.Ports.Repository
{
    public interface IUserAuthRepository
    {

        Task<User> FindUser (string username, string password);

    }
}
