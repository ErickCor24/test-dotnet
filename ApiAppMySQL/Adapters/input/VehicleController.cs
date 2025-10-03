using ApiAppMySQL.Core.Domain.Exceptions;
using ApiAppMySQL.Core.Domain.Models;
using ApiAppMySQL.Core.Ports.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAppMySQL.Adapters.input
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VehicleController : ControllerBase
    {

        private readonly IModelService<Vehicle> _service;

        public VehicleController(IModelService<Vehicle> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var vehicles = await _service.GetAllAsync();
                return StatusCode(StatusCodes.Status200OK,
                    new { isSuccesss = true, result = vehicles});

            } catch (EmptyGetException)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new {isSuccess = false , result = "Error Internal, Don't found vehicles"});
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Vehicle entity)
        {
            try
            {
                await _service.AddAsync(entity);
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, result = "Vehicle registred succesfully" });
            }
            catch (AddEntityException)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { isSuccess = false, result = "Error Internal, Don't registred vehicle" });
            }
        }

        [HttpGet ("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var vehicle = await _service.GetVehicleById(id);
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, result = vehicle });
            }
            catch (EmptyGetException)
            {
                return StatusCode(StatusCodes.Status204NoContent, new { isSuccess = false, result = "Error Internal, Don't found vehicle by id" });
            }
            catch (InternalServerException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { isSuccess = false, result = $"Error Internal, {ex.Message}" });
            }
        }

    }
}
