using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;

namespace Inventory_Stock_and_POS.Services.Interface;

public interface IUnitService
{
    Task<PagedResult<UnitResDto>> GetByPageAsync(int pageNumber = 1 , int pageSize = 10);
    Task<List<UnitResDto>> GetAllAsync();
    Task<UnitResDto> GetByIdAsync(int id);
    Task<UnitResDto> CreateAsync(UnitReqDto req);
    Task<UnitResDto> UpdateAsync(int id,UnitReqDto req);
    Task<bool> DeleteAsync(int id);
}