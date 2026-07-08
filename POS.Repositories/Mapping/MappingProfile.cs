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
        CreateMap<Sale, SaleDto>()
            .ForMember(dto => dto.RowVersion, opt => opt.MapFrom(src => Convert.ToBase64String(src.RowVersion)));
        CreateMap<SaleDto, Sale>()
            .ForMember(sale => sale.Folio, options => options.Ignore())
            .ForMember(sale => sale.CreatedDate, options => options.Ignore())
            .ForMember(sale => sale.UpdatedDate, options => options.Ignore())
            .ForMember(sale => sale.RowVersion, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.RowVersion) ? null : Convert.FromBase64String(src.RowVersion)));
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
