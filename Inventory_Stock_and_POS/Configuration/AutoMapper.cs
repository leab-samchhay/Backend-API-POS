using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Models;

namespace Inventory_Stock_and_POS.Configuration;

public class AutoMapper : Profile
{
    public AutoMapper()
    {
        CreateMap<CustomerResDto , Customer>().ReverseMap();
        CreateMap<CustomerReqDto , Customer>().ReverseMap();
        
        CreateMap<CategoryResDto , Category>().ReverseMap();
        CreateMap<CategoryReqDto , Category>().ReverseMap();
        
        CreateMap<SupplierResDto , Supplier>().ReverseMap();
        CreateMap<SupplierReqDto , Supplier>().ReverseMap();
        
        CreateMap<PurchaseResDto , Purchase>().ReverseMap();
        CreateMap<PurchaseReqDto , Purchase>().ReverseMap();
        
        CreateMap<UserResDto , User>().ReverseMap();
        CreateMap<LoginReqDto, User>().ReverseMap();
        CreateMap<RegisterReqDto, User>().ReverseMap();
        
        CreateMap<BrandResDto, Brand>().ReverseMap();
        CreateMap<BrandReqDto, Brand>().ReverseMap();
    }
    
}