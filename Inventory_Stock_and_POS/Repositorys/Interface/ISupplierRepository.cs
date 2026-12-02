using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface ISupplierRepository
{
    Task<PagedResult<Supplier>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<Supplier>> GetAllSuppliers();
    Task<Supplier> GetSupplierById(int id);
    Task<Supplier> CreateSupplier(Supplier supplier);
    Task<Supplier> UpdateSupplier(Supplier supplier);
    Task<bool> DeleteSupplier(Supplier supplier);
}