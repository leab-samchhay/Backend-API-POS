using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Repositorys.Interface;

public interface IUserRepository
{
    Task<PagedResult<User>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<User>> GetAllUsers();
    Task<User> GetUserById(int id);
    Task<User?> GetUserByEmail(string email);
    Task<User?> GetUserByUsername(string username);
    Task<User> RegisterUser(User req);
    Task<User> UpdateUser(User req);
    Task<User> LoginUser(User req);
    Task<bool> DeleteUser(User req);
}