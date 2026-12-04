using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface IUnitRepository
{
    Task<PagedResult<Unit>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<Unit>> GetAllAsync();
    Task<Unit> GetByIdAsync(int id);
    Task<Unit> CreateAsync(Unit unit);
    Task<Unit> UpdateAsync(Unit unit);
    Task<bool> DeleteAsync(Unit unit);
}