using Application.Dtos.CategoryDtos;
using Application.Dtos.MenuItemDtos;
using Application.Dtos.RestaurantTableDtos;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryCreateDto>().ReverseMap();
            CreateMap<Category, CategoryUpdateDto>().ReverseMap();
            CreateMap<Category, CategoryResultDto>().ReverseMap();

            CreateMap<MenuItem, MenuItemCreateDto>().ReverseMap();
            CreateMap<MenuItem, MenuItemUpdateDto>().ReverseMap();
            CreateMap<MenuItem, MenuItemResultDto>().ReverseMap();

            CreateMap<RestaurantTable, CreateTableDto>().ReverseMap();
            CreateMap<RestaurantTable, UpdateTableDto>().ReverseMap();
            CreateMap<RestaurantTable, ResultTableDto>().ReverseMap();
        }
    }
}
