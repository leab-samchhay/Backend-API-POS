using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface ICustomerService
{
    Task<List<CustomerResDto>> GetAllAsync();
    Task<CustomerResDto?> GetByIdAsync(int id);
    Task<CustomerResDto> CreateAsync(CustomerReqDto req);
    Task<CustomerResDto?> UpdateAsync(int id, CustomerReqDto req);
    Task<bool> DeleteAsync(int id);
}
