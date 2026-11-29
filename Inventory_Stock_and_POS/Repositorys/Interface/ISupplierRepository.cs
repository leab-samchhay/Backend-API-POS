using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface ISupplierRepository
{
    Task<List<Supplier>> GetAllSuppliers();
    Task<Supplier> GetSupplierById(int id);
    Task<Supplier> CreateSupplier(Supplier supplier);
    Task<Supplier> UpdateSupplier(Supplier supplier);
    Task<bool> DeleteSupplier(Supplier supplier);
}