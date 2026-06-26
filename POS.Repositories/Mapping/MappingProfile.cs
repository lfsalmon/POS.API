using AutoMapper;
using POS.Domain.DTOs;
using POS.Domain.DTOs.CashClosure;
using POS.Domain.Models;

namespace POS.Repositories.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Setting, SettingDto>().ReverseMap();
        CreateMap<SaleDetail, SaleDetailDto>().ReverseMap();
        CreateMap<Tables, TableDto>().ReverseMap();
        CreateMap<Product, ProductDto>().ReverseMap();
        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<Sale, SaleDto>();
        CreateMap<SaleDto, Sale>()
            .ForMember(sale => sale.Folio, options => options.Ignore())
            .ForMember(sale => sale.CreatedDate, options => options.Ignore())
            .ForMember(sale => sale.UpdatedDate, options => options.Ignore());
        CreateMap<CashClosurePaymentSummary, CashClosurePaymentSummaryDto>();
        CreateMap<CashClosure, CashClosureDto>()
            .ForMember(dto => dto.UserName, options => options.Ignore());
        CreateMap<CashClosureDto, CashClosure>()
            .ForMember(entity => entity.Folio, options => options.Ignore())
            .ForMember(entity => entity.CreatedDate, options => options.Ignore())
            .ForMember(entity => entity.User, options => options.Ignore())
            .ForMember(entity => entity.PaymentSummaries, options => options.Ignore());
    }
}
