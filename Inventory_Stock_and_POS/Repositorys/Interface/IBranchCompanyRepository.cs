using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface IBranchCompanyRepository
{
    Task<PagedResult<BranchCompany>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<BranchCompany>> GetAllBrands();
    Task<BranchCompany> GetBrandById(int id);
    Task<BranchCompany> CreateAsync(BranchCompany brand);
    Task<BranchCompany> UpdateAsync(BranchCompany brand);
    Task<bool> DeleteBrand(BranchCompany brand);
}