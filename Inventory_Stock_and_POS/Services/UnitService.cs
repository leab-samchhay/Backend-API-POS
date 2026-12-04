using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;

namespace Inventory_Stock_and_POS.Services;

public class UnitService : IUnitService
{
    private readonly IUnitRepository _repository;
    private readonly IMapper _mapper;

    public UnitService(IUnitRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<PagedResult<UnitResDto>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data  = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<UnitResDto>
        {
            PageNumber = data.PageNumber,
            PageSize = data.PageSize,
            TotalPages = data.TotalPages,
            TotalRecords = data.TotalRecords,
            Data = _mapper.Map<List<UnitResDto>>(data.Data)
        };
    }

    public async Task<List<UnitResDto>> GetAllAsync()
    {
        var data =  await _repository.GetAllAsync();
        return _mapper.Map<List<UnitResDto>>(data);
    }

    public async Task<UnitResDto> GetByIdAsync(int id)
    {
        var data = await _repository.GetByIdAsync(id);
        return _mapper.Map<UnitResDto>(data);
    }

    public async Task<UnitResDto> CreateAsync(UnitReqDto req)
    {
        if (req == null)
        {
            throw new Exception("Req is null");
        }

        var unit = _mapper.Map<Unit>(req);
        var result = await _repository.CreateAsync(unit);
        return _mapper.Map<UnitResDto>(result);
    }

    public async Task<UnitResDto> UpdateAsync(int id, UnitReqDto req)
    {
        if (id < 0)
        {
            throw new Exception("ID is less than 0");
        }

        if (req == null)
        {
            throw new Exception("Req is null");
        }
        var unit = await _repository.GetByIdAsync(id);
        if (unit == null)
        {
            throw new Exception("Unit is not found");
        }

        _mapper.Map(req, unit);
        var result = await _repository.UpdateAsync(unit);
        return _mapper.Map<UnitResDto>(result);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id < 0)
        {
            throw new Exception("ID is null");
        }

        var unit = await _repository.GetByIdAsync(id);
        if (unit == null)
        {
            throw new Exception("Unit not found");
        }
        await _repository.DeleteAsync(unit);
        return true;
    }
}