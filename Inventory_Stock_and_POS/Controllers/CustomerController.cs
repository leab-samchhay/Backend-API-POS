using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_Stock_and_POS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _service;
    public CustomerController(ICustomerService service)
    {
        _service = service;
    }
    
    [HttpGet("get-byPage")]
    public async Task<IActionResult> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data  = await _service.GetByPageAsync(pageNumber, pageSize);
        return ApiResponse.Success(data);
    }

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAllAsync()
    {
        var data = await _service.GetAllAsync();
        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAsync(int id)
    {
        var data = await _service.GetByIdAsync(id);
        if (data == null)
        {
            return NotFound(new { message = $"Customer with ID {id} not found." });
        }
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CustomerReqDto req)
    {
        var data = await _service.CreateAsync(req);
        return Ok(data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] CustomerReqDto req)
    {
        var data = await _service.UpdateAsync(id, req);
        if (data == null)
        {
            return NotFound(new { message = $"Customer with ID {id} not found." });
        }
        return Ok(data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result)
        {
            return NotFound(new { message = $"Customer with ID {id} not found." });
        }
        return Ok(new { message = "Customer deleted successfully." });
    }
}
