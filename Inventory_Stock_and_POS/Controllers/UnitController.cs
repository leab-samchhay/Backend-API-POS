using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Services;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_Stock_and_POS.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UnitController : ControllerBase
{
    private readonly IUnitService _service;
    public UnitController(IUnitService service)
    {
        _service = service;
    }

    [HttpGet("get-byPage")]
    public async Task<IActionResult> GetUnitsByPage(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _service.GetByPageAsync(pageNumber, pageSize);
        return ApiResponse.Success(data);
    }

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAllAsync()
    {
        var data = await _service.GetAllAsync();
        return ApiResponse.Success(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var data = await _service.GetByIdAsync(id);
        return ApiResponse.Success(data);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(UnitReqDto req)
    {
        var data = await _service.CreateAsync(req);
        return ApiResponse.Success(data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, UnitReqDto req)
    {
        var data = await _service.UpdateAsync(id, req);
        return ApiResponse.Success(data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var data = await _service.DeleteAsync(id);
        return ApiResponse.Success(data);
    }
}