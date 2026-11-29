using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface IUserService
{
    Task<List<UserResDto>>  GetAllUsers();
    Task<UserResDto> GetUserById(int id);
    Task<UserResDto> GetUserByEmail(string email);
    Task<UserResDto> GetUserByUsername(string username);
    Task<LoginResDto> LoginUser(LoginReqDto req);
    Task<UserResDto> RegisterUser(RegisterReqDto req);
    Task<UserResDto> UpdateUser(int id, RegisterReqDto req);
    Task<bool> DeleteUser(int id);
}