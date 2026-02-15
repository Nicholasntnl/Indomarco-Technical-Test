using Microsoft.AspNetCore.Mvc;
using Indomarco.Infrastructure.Services;
using Indomarco.Domain.Entities;
using Indomarco.API.Responses;

namespace Indomarco.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _service;

        public CustomerController(CustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _service.GetAllAsync();

            return Ok(new ApiResponse<List<Customer>>
            {
                Message = "Success",
                Data = data
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _service.GetByIdAsync(id);

            if (data == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Message = "Customer not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<Customer>
            {
                Message = "Success",
                Data = data
            });
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Customer customer)
        {
            var result = await _service.CreateAsync(customer);

            return Ok(new ApiResponse<Customer>
            {
                Message = "Customer created successfully",
                Data = result
            });
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] Customer customer)
        {
            await _service.UpdateAsync(customer);

            return Ok(new ApiResponse<string>
            {
                Message = "Customer updated successfully",
                Data = null
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            return Ok(new ApiResponse<string>
            {
                Message = "Customer deleted successfully",
                Data = null
            });
        }
    }
}
