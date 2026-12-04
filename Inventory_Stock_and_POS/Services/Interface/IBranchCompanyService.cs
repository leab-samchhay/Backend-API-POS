using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface IBranchCompanyService
{
    Task<PagedResult<BranchCompanyResDto>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<BranchCompanyResDto>> GetAllBrands();
    Task<BranchCompanyResDto> GetBrand(int id);
    Task<BranchCompanyResDto> CreateBrandAsync(BranchCompanyReqDto req);
    Task<BranchCompanyResDto> UpdateBrandAsync(BranchCompanyReqDto req, int id);
    Task<bool> DeleteBrand(int id);
}