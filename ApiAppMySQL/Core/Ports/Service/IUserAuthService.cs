using ApiAppMySQL.Core.Domain.Models;

namespace ApiAppMySQL.Core.Ports.Service
{
    public interface IUserAuthService
    {
        Task<User> FindUserByUsernameAndPassword(string username, string password);

    }
}
