using AutoMapper;
using POS.Domain.DTOs;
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
    }
}
