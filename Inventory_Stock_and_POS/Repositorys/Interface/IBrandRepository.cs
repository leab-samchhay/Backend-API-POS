using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface IBrandRepository
{
    Task<PagedResult<Brand>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<Brand>> GetAllBrands();
    Task<Brand> GetBrandById(int id);
    Task<Brand> CreateAsync(Brand brand);
    Task<Brand> UpdateAsync(Brand brand);
    Task<bool> DeleteBrand(Brand brand);
}