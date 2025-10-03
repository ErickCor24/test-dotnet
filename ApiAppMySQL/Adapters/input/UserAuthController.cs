using ApiAppMySQL.Core.Domain.Exceptions;
using ApiAppMySQL.Core.Domain.Models;
using ApiAppMySQL.Core.Ports.Service;
using ApiAppMySQL.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAppMySQL.Adapters.input
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class UserAuthController : ControllerBase
    {

        private readonly IUserAuthService _authService;
        private readonly UtilitiesService _utility;

        public UserAuthController(IUserAuthService authService, UtilitiesService utility)
        {
            _authService = authService;
            _utility = utility;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]User data)
        {
            try
            {
                //1. Find User 
                var user = await _authService.FindUserByUsernameAndPassword(data.Email, data.Password);

                //2. Generate JWT Token
                var token = _utility.GenerateJwtToken(user);
                return Ok(new { token });

            }
            catch (InvalidOperationException)
            {
                return BadRequest("Error finding user by username and password");
            }
            catch (EmptyGetException)
            {
                return NotFound("No user found with the provided credentials" + data.Email);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }

        }
    }
}