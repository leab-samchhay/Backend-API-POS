using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface ISupplierService 
{
    Task<List<SupplierResDto>>  GetAllSuppliers();
    Task<SupplierResDto> GetSupplier(int id);
    Task<SupplierResDto> CreateSupplier(SupplierReqDto req);
    Task<SupplierResDto> UpdateSupplier(int id, SupplierReqDto req);
    Task<bool> DeleteSupplier(int id);
}