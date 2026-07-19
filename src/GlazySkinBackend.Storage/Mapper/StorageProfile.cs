using AutoMapper;
using GlazySkin.Domain.Models;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.Entities.Models;

namespace GlazySkinBackend.Stroage.Mapper;

internal class StorageProfile:Profile
{
    public StorageProfile()
    {

        CreateMap<CartProduct, CartProductDto>().ReverseMap(); 
        CreateMap<Category, CategoryDto>()
            .ForMember(d=>d.Id, s=>s.MapFrom(c=>c.CategoryId)) 
            .ForMember(d=>d.Name, s=>s.MapFrom(c=>c.Name)).ReverseMap();
        
        CreateMap<User, UserDto>()
            .ForMember(d=>d.CartId, s=>s.MapFrom(u=>u.Cart.CartId))
            .ReverseMap();

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.OrderCreatedAt, s => s.MapFrom(o => o.CreatedAt))
            .ForMember(d => d.OrderId, s => s.MapFrom(o => o.OrderId));

        CreateMap<OrderItem, OrderItemDto>(); 
        
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Id, s => s.MapFrom(p => p.ProductId))
            .ForMember(d => d.CategoryId ,s => s.MapFrom(p => p.CategoryId));
    }
}