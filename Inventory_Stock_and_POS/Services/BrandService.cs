using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;

namespace Inventory_Stock_and_POS.Services;

public class BrandService : IBrandService
{
    private readonly IBrandRepository _repository;
    private IMapper _mapper;

    public BrandService(IBrandRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<BrandResDto>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<BrandResDto>
        {
            PageNumber = data.PageNumber,
            PageSize = data.PageSize,
            TotalPages = data.TotalPages,
            TotalRecords = data.TotalRecords,
            Data = _mapper.Map<List<BrandResDto>>(data.Data)
        };
    }
    public async Task<List<BrandResDto>> GetAllBrands()
    {
        var brands = await _repository.GetAllBrands();
        return _mapper.Map<List<BrandResDto>>(brands);
    }

    public async Task<BrandResDto> GetBrand(int id)
    {
        if (id <= 0)
        {
            throw new Exception("Id is null");
        }

        var brand = await _repository.GetBrandById(id);
        return _mapper.Map<BrandResDto>(brand);
    }

    public async Task<BrandResDto> CreateBrandAsync(BrandReqDto req)
    {
        var newBrand = _mapper.Map<BrandReqDto, Brand>(req);
        var result = await _repository.CreateAsync(newBrand);
        return _mapper.Map<BrandResDto>(result);
    }

    public async Task<BrandResDto> UpdateBrandAsync(BrandReqDto req, int id)
    {
        if (id <= 0)
        {
            throw new Exception("Id is null");
        }
        var entity = await _repository.GetBrandById(id);
        if (entity == null)
        {
            throw new Exception("Brand not found");
        }
        
        _mapper.Map(req, entity);
        var result = await _repository.UpdateAsync(entity);
        return _mapper.Map<BrandResDto>(result);
    }

    public async Task<bool> DeleteBrand(int id)
    {
        var entity = await _repository.GetBrandById(id);
        if (entity == null)
        {
            return false;
        }
        
        return await _repository.DeleteBrand(entity);
    }
}