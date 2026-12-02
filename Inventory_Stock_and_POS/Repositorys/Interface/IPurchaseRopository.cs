using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface IPurchaseRopository
{
    Task<PagedResult<Purchase>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<Purchase>> GetPurchasesAsync();
    Task<Purchase> GetPurchaseByIdAsync(int id);
    Task<Purchase> CreatePurchaseAsync(Purchase purchase);
    Task<Purchase> UpdatePurchaseAsync(Purchase purchase);
    Task<bool> DeletePurchaseAsync(Purchase purchase);
}