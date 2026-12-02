using AutoMapper;
using Azure.Core;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;

namespace Inventory_Stock_and_POS.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;
    private readonly IMapper _mapper;

    public SupplierService(ISupplierRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<SupplierResDto>> GetByPageAsync(int pageNumber, int pageSize)
    {
        var supplier = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<SupplierResDto>
        {
            PageNumber = supplier.PageNumber,
            PageSize = supplier.PageSize,
            TotalPages = supplier.TotalPages,
            TotalRecords = supplier.TotalRecords,
            Data = _mapper.Map<List<SupplierResDto>>(supplier.Data)
        };
    }
    public async Task<List<SupplierResDto>> GetAllSuppliers()
    {
        var supplier = await _repository.GetAllSuppliers();
        return _mapper.Map<List<SupplierResDto>>(supplier);
    }

    public async Task<SupplierResDto> GetSupplier(int id)
    {
        var supplier = await _repository.GetSupplierById(id);
        return _mapper.Map<SupplierResDto>(supplier);
    }

    public async Task<SupplierResDto> CreateSupplier(SupplierReqDto req)
    {
        if (req == null)
        {
            throw new Exception("Supplier req is null");
        }

        var newData = _mapper.Map<SupplierReqDto, Supplier>(req);
        var result = await _repository.CreateSupplier(newData);
        return _mapper.Map<SupplierResDto>(result);
    }

    public async Task<SupplierResDto> UpdateSupplier(int id, SupplierReqDto req)
    {
        var emtity = await _repository.GetSupplierById(id);
        if (emtity == null)
        {
            throw new Exception("Supplier not found");
        }

        _mapper.Map(req, emtity);
        await _repository.UpdateSupplier(emtity);
        return _mapper.Map<SupplierResDto>(emtity);
    }

    public async Task<bool> DeleteSupplier(int id)
    {
        var emtity = await _repository.GetSupplierById(id);
        if (emtity == null)
        {
            throw new Exception("Data not found");
        }
        
        return await _repository.DeleteSupplier(emtity);
    }
    
}