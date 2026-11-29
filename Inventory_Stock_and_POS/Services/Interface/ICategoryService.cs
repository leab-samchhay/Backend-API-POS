using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface ICategoryService
{
    Task<List<CategoryResDto>> GetAllCategoriesAsync();
    Task<CategoryResDto> GetCategoryAsync(int id);
    Task<CategoryResDto> CreateCategoryAsync(CategoryReqDto req);
    Task<CategoryResDto> UpdateCategoryAsync(int id , CategoryReqDto req);
    Task<bool> DeleteCategoryAsync(int id);
}