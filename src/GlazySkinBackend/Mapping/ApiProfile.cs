using AutoMapper;
using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using GlazySkinBackend.Models.Responses.ForGet;

namespace GlazySkinBackend.Mapping;

public class ApiProfile:Profile
{
    public ApiProfile()
    {
        CreateMap<UserSignOnRequest, SignOnCommand>();
        
        CreateMap<CategoryDto, UpdateCategoryResponse>()
            .ForMember(c => c.CategoryId, s => s.MapFrom(c => c.Id))
            .ForMember(c => c.Title, s => s.MapFrom(c => c.Name));

        CreateMap<OrderDto, GetOrderResponse>();

        CreateMap<GetProductResponse, ProductDto>()
            .ForMember(d => d.Id, s => s.MapFrom(p => p.ProductId))
            .ForMember(d => d.Name, s => s.MapFrom(p => p.Title))
            .ForMember(d => d.CategoryId, s => s.MapFrom(p => p.CategoryId))
            .ForMember(d => d.Price, s => s.MapFrom(p => p.Price));

        CreateMap<UserDto, GetUserResponse>();
    }
}