using AutoMapper;
using catalog_api.Models;
using catalog_api.Dtos;
using catalog_api.Events;

namespace catalog_api.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>();
            CreateMap<Product, ProductPartialUpdateDto>();
            CreateMap<ProductPartialUpdateDto, Product>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Product, ProductCreatedEvent>();
        }
    }
}
