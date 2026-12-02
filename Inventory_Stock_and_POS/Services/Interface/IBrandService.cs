using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface IBrandService
{
    Task<PagedResult<BrandResDto>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<BrandResDto>> GetAllBrands();
    Task<BrandResDto> GetBrand(int id);
    Task<BrandResDto> CreateBrandAsync(BrandReqDto req);
    Task<BrandResDto> UpdateBrandAsync(BrandReqDto req, int id);
    Task<bool> DeleteBrand(int id);
}