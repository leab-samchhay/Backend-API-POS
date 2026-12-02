using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface IPurchaseService
{
    Task<PagedResult<PurchaseResDto>> GetByPageAsync(int pageNumber, int pageSize);
    Task<List<PurchaseResDto>> GetAllPurchasesAsync();
    Task<PurchaseResDto> GetPurchaseByIdAsync(int id);
    Task<PurchaseResDto> CreatePurchaseAsync(PurchaseReqDto req);
    Task<PurchaseResDto> UpdatePurchaseAsync(int id, PurchaseReqDto req);
    Task<bool> DeletePurchaseAsync(int id);
}