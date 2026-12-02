using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_Stock_and_POS.Controllers;

[Route("api/[controller]")]
[ApiController]
// [Authorize]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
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
    public async Task<List<CategoryResDto>> GetAllCategoriesAsync()
    {
        var dat = await _service.GetAllCategoriesAsync();
        return dat;
    }

    [HttpGet("{id}")]
    public async Task<CategoryResDto> GetCategoryAsync(int id)
    {
        var dat = await _service.GetCategoryAsync(id);
        return dat;
    }

    [HttpPost]
    public async Task<CategoryResDto> CreateCategoryAsync(
        [FromForm] CategoryReqDto req)
    {
        var category = await _service.CreateCategoryAsync(req);
        return category;
    }

    [HttpPut("{id}")]
    public async Task<CategoryResDto> UpdateCategoryAsync(
        int id,
        [FromForm] CategoryReqDto req)
    {
        var category = await _service.UpdateCategoryAsync(id, req);
        return category;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategoryAsync(int id)
    {
        await _service.DeleteCategoryAsync(id);

        return Ok(new
        {
            message = "Category deleted successfully."
        });
    }
}