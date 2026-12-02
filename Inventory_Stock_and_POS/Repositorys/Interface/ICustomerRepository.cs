using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface ICustomerRepository
{
    Task<PagedResult<Customer>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> AddAsync(Customer customer);
    Task<Customer> UpdateAsync(Customer customer);
    Task<bool> DeleteAsync(Customer customer);
}
