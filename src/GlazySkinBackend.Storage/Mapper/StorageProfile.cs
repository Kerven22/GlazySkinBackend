using AutoMapper;
using GlazySkin.Domain.Models;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.Entities.Models;

namespace GlazySkinBackend.Stroage.Mapper;

internal class StorageProfile:Profile
{
    public StorageProfile()
    {
        CreateMap<Category, CategoryDto>()
            .ForMember(d=>d.Id, s=>s.MapFrom(c=>c.CategoryId)) 
            .ForMember(d=>d.Name, s=>s.MapFrom(c=>c.Name));
        
        CreateMap<User, UserDto>().ReverseMap();

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.CreatedAt, s => s.MapFrom(o => o.OrderCreatedAt));

        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Id, s => s.MapFrom(p => p.ProductId));
    }
}