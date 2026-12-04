using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;

namespace Inventory_Stock_and_POS.Services;

public class BranchCompanyService : IBranchCompanyService
{
    private readonly IBranchCompanyRepository _repository;
    private readonly IMapper _mapper;

    public BranchCompanyService(IBranchCompanyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<PagedResult<BranchCompanyResDto>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<BranchCompanyResDto>
        {
            PageNumber = data.PageNumber,
            PageSize = data.PageSize,
            TotalPages = data.TotalPages,
            TotalRecords = data.TotalRecords,
            Data = _mapper.Map<List<BranchCompanyResDto>>(data.Data)
        };
    }

    public async Task<List<BranchCompanyResDto>> GetAllBrands()
    {
        var data = await _repository.GetAllBrands();
        return _mapper.Map<List<BranchCompanyResDto>>(data);
    }

    public async Task<BranchCompanyResDto> GetBrand(int id)
    {
        var data = await _repository.GetBrandById(id);
        return _mapper.Map<BranchCompanyResDto>(data);
    }

    public async Task<BranchCompanyResDto> CreateBrandAsync(BranchCompanyReqDto req)
    {
        if (req == null)
        {
            throw new Exception("Request is null");
        }
        var brand = _mapper.Map<BranchCompany>(req);
        var result = await _repository.CreateAsync(brand);
        return _mapper.Map<BranchCompanyResDto>(result);
    }

    public async Task<BranchCompanyResDto> UpdateBrandAsync(BranchCompanyReqDto req, int id)
    {
        if (id < 0)
        {
            throw new Exception("Id is must be greater than 0");
        }
        var brand = await _repository.GetBrandById(id);
        if (brand == null)
        {
            throw new Exception("Brand is not found");
        }
        
        _mapper.Map(req, brand);
        var result = await _repository.UpdateAsync(brand);
        return _mapper.Map<BranchCompanyResDto>(result);
    }

    public async Task<bool> DeleteBrand(int id)
    {
        if (id < 0)
        {
            throw new Exception("Id is must be greater than 0");
        }
        var brand = await _repository.GetBrandById(id);
        if (brand == null)
        {
            throw new Exception("Brand is not found");
        }
        
        return await _repository.DeleteBrand(brand);
    }
}