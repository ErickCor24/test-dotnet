using ApiAppMySQL.Core.Domain.Exceptions;
using ApiAppMySQL.Core.Domain.Models;
using ApiAppMySQL.Core.Ports.Repository;
using ApiAppMySQL.Core.Ports.Service;

namespace ApiAppMySQL.Core.Services
{
    public class UserAuthService : IUserAuthService
    {

        private readonly IUserAuthRepository _userAuthRepository;

        public UserAuthService(IUserAuthRepository userAuthRepository)
        {
            _userAuthRepository = userAuthRepository;
        }

        public async Task<User> FindUserByUsernameAndPassword(string username, string password)
        {
            try
            {
                return await _userAuthRepository.FindUser(username, password);
            } catch (InvalidOperationException)
            {
                throw new InvalidOperationException("Error finding user by username and password");
            } catch (EmptyGetException)
            {
                throw new EmptyGetException("No user found with the provided credentials");
            }
        }
    }
}
