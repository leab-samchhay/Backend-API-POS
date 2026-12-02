using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface ICustomerService
{
    Task<PagedResult<CustomerResDto>> GetByPageAsync(int pageNumber, int pageSize);
    Task<List<CustomerResDto>> GetAllAsync();
    Task<CustomerResDto?> GetByIdAsync(int id);
    Task<CustomerResDto> CreateAsync(CustomerReqDto req);
    Task<CustomerResDto?> UpdateAsync(int id, CustomerReqDto req);
    Task<bool> DeleteAsync(int id);
}
