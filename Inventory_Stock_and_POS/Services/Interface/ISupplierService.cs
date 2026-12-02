using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface ISupplierService 
{
    Task<PagedResult<SupplierResDto>> GetByPageAsync(int pageNumber, int pageSize);
    Task<List<SupplierResDto>>  GetAllSuppliers();
    Task<SupplierResDto> GetSupplier(int id);
    Task<SupplierResDto> CreateSupplier(SupplierReqDto req);
    Task<SupplierResDto> UpdateSupplier(int id, SupplierReqDto req);
    Task<bool> DeleteSupplier(int id);
}