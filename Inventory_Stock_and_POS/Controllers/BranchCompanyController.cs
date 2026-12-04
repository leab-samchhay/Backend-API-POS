using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_Stock_and_POS.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BranchCompanyController : ControllerBase
{
    private readonly IBranchCompanyService _service;

    public BranchCompanyController(IBranchCompanyService service)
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
    public async Task<IActionResult> GetBrands()
    {
        var data = await _service.GetAllBrands();
        return ApiResponse.Success(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBrand(int id)
    {
        var data = await _service.GetBrand(id);
        return ApiResponse.Success(data);
    }

    [HttpPost]
    public async Task<IActionResult> AddBrand([FromBody] BranchCompanyReqDto req)
    {
        var data = await _service.CreateBrandAsync(req);
        return ApiResponse.Success(data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBrand([FromBody] BranchCompanyReqDto req, int id)
    {
        var data = await _service.UpdateBrandAsync(req, id);
        return ApiResponse.Success(data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBrand(int id)
    {
        var data = await _service.DeleteBrand(id);
        return ApiResponse.Success(data);
    }
}