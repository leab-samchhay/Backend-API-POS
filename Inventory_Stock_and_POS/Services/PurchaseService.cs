using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;

namespace Inventory_Stock_and_POS.Services;

public class PurchaseService : IPurchaseService
{
    private readonly IPurchaseRopository _repository;
    private readonly ISupplierService _serviceSupplier;
    private IMapper _mapper;

    public PurchaseService(IPurchaseRopository repository, IMapper mapper, ISupplierService serviceSupplier)
    {
        _repository = repository;
        _serviceSupplier = serviceSupplier;
        _mapper = mapper;
    }

    public async Task<PagedResult<PurchaseResDto>> GetByPageAsync(int pageNumber, int pageSize)
    {
        var purchase = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<PurchaseResDto>
        {
            PageNumber = purchase.PageNumber,
            PageSize = purchase.PageSize,
            TotalPages = purchase.TotalPages,
            TotalRecords = purchase.TotalRecords,
            Data = _mapper.Map<List<PurchaseResDto>>(purchase.Data)
        };
    }
    public async Task<List<PurchaseResDto>> GetAllPurchasesAsync()
    {
        var purchases = await _repository.GetPurchasesAsync();
        return _mapper.Map<List<PurchaseResDto>>(purchases);
    }

    public async Task<PurchaseResDto> GetPurchaseByIdAsync(int id)
    {
        if (id == null)
        {
            throw new Exception("Id is null");
        }
        var purchase = await _repository.GetPurchaseByIdAsync(id);
        return _mapper.Map<PurchaseResDto>(purchase);
        
    }

    public async Task<PurchaseResDto> CreatePurchaseAsync(PurchaseReqDto req)
    {
        var supplierId = await _serviceSupplier.GetSupplier(req.SupplierId);
        if (supplierId == null)
        {
            throw new Exception($"Supplier not found: {req.SupplierId}");
        }

        if (req.InvoiceNumber == null)
        {
            throw new Exception("Invoice Number is null");
        }

        var purchase = _mapper.Map<Purchase>(req);
        var result = await _repository.CreatePurchaseAsync(purchase);
        return _mapper.Map<PurchaseResDto>(result);
    }

    public async Task<PurchaseResDto> UpdatePurchaseAsync(int id, PurchaseReqDto req)
    {
        if (id == null)
        {
            throw new Exception("Id is null");
        }
        
        var emtity = await _repository.GetPurchaseByIdAsync(id);
        if (emtity == null)
        {
            throw new Exception($"Purchase not found: {id}");
        }
        
        if (req.InvoiceNumber == null)
        {
            throw new Exception("Invoice Number is null");
        }
        
        _mapper.Map(req, emtity);
        var result = await _repository.UpdatePurchaseAsync(emtity);
        return _mapper.Map<PurchaseResDto>(result);
    }

    public async Task<bool> DeletePurchaseAsync(int id)
    {
        if (id == null)
        {
            throw new Exception("Id is null");
        }

        var emtity = await _repository.GetPurchaseByIdAsync(id);
        var result = await _repository.DeletePurchaseAsync(emtity);
        return result;
    }
}