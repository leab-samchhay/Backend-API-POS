using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface ICategoryRepository
{
    Task<PagedResult<Category>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<Category>> GetAllCategoriesAsync();
    Task<Category> GetCategoryByIdAsync(int id);
    Task<Category> CreateCategoryAsync(Category category);
    Task<Category> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(Category category);
    
}