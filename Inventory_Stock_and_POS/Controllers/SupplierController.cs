using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_Stock_and_POS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SupplierController : ControllerBase 
{
    private readonly ISupplierService _service;

    public SupplierController(ISupplierService service)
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
    public async Task<ActionResult> GetAll()
    {
        var data = await _service.GetAllSuppliers();
        
        return Ok(new 
        { 
            success = true,
            message = "Suppliers successfully retrieved.", 
            data = data 
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var data = await _service.GetSupplier(id);
        
        if (data == null)
        {
            return NotFound(new { success = false, message = "Supplier not found." });
        }

        return Ok(new 
        { 
            success = true,
            message = "Supplier successfully retrieved.", 
            data = data 
        });
    }

    [HttpPost]
    public async Task<ActionResult<SupplierResDto>> CreateSupplier(SupplierReqDto req)
    {
        var data = await _service.CreateSupplier(req);
        return Ok(new { success = true, message = "Supplier successfully created." });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SupplierResDto>> UpdateSupplier(int id, SupplierReqDto req)
    {
        var data = await _service.UpdateSupplier(id, req);
        return Ok(new { success = true, message = "Supplier successfully updated." });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<SupplierResDto>> DeleteSupplier(int id)
    {
        var data = await _service.DeleteSupplier(id);
        return Ok(new { success = true, message = "Supplier successfully deleted." });
    }
}