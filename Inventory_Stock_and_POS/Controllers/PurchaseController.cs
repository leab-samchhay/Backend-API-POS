using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_Stock_and_POS.Controllers;
[Route("api/[controller]")]
[ApiController]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _service;
    public PurchaseController(IPurchaseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult> GetPurchasesAsync()
    {
        var dat = await _service.GetAllPurchasesAsync();
        return Ok(new { success = true, message = "Purchase successfully retrieved.",data = dat });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetSupplier(int id)
    {
        var data = await _service.GetPurchaseByIdAsync(id);
        return Ok(new { success = true, message = "Supplier successfully retrieved.",data = data });
    }

    [HttpPost]
    public async Task<ActionResult> CreateSupplierAsync(PurchaseReqDto req)
    {
        var data = await _service.CreatePurchaseAsync(req);
        return Ok(new { success = true, message = "Supplier successfully added.", data = data });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateSupplierAsync(int id, PurchaseReqDto req)
    {
        var data = await _service.UpdatePurchaseAsync(id, req);
        return Ok(new { success = true, message = "Supplier successfully updated.",data = data });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteSupplierAsync(int id)
    {
        var data = await _service.DeletePurchaseAsync(id);
        return Ok(new { success = true, message = "Supplier successfully deleted.",data = data });
    }
}