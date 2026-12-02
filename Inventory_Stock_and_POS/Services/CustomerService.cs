using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;

namespace Inventory_Stock_and_POS.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    private readonly IMapper _mapper;

    public CustomerService(ICustomerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<CustomerResDto>> GetByPageAsync(int pageNumber, int pageSize)
    {
        var customers = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<CustomerResDto>
        {
            PageNumber = customers.PageNumber,
            PageSize = customers.PageSize,
            TotalPages = customers.TotalPages,
            TotalRecords = customers.TotalRecords,
            Data = _mapper.Map<List<CustomerResDto>>(customers.Data)
        };
    }
    public async Task<List<CustomerResDto>> GetAllAsync()
    {
        var customer = await _repository.GetAllAsync();
        return _mapper.Map<List<CustomerResDto>>(customer);
    }

    public async Task<CustomerResDto?> GetByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);
        if (customer == null)
        {
            return null;
        }
        return _mapper.Map<CustomerResDto>(customer);
    }

    public async Task<CustomerResDto> CreateAsync(CustomerReqDto req)
    {
        if (req == null)
        {
            throw new ArgumentNullException(nameof(req));
        }
        var newData = _mapper.Map<CustomerReqDto, Customer>(req);
        var result = await _repository.AddAsync(newData);
        return _mapper.Map<CustomerResDto>(result);
    }

    public async Task<CustomerResDto?> UpdateAsync(int id, CustomerReqDto req)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return null;
        }
        
        _mapper.Map(req, entity);
        var result = await _repository.UpdateAsync(entity);
        return _mapper.Map<CustomerResDto>(result);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            return false;
        }
        return await _repository.DeleteAsync(entity);
    }
}
