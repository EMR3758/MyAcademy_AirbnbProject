using AutoMapper;
using MyAcademy_AirbnbProject.Dtos.CategoryDtos;
using MyAcademy_AirbnbProject.Dtos.CityDtos;
using MyAcademy_AirbnbProject.Dtos.HouseDtos;
using MyAcademy_AirbnbProject.Dtos.ReviewDtos;
using MyAcademy_AirbnbProject.Entities;

namespace MyAcademy_AirbnbProject.Mapping
{
    public class GeneralMapping:Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category,CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<House, CreateHouseDto>().ReverseMap();
            CreateMap<House, UpdateHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();
            CreateMap<House, ResultByIdDto>().ReverseMap();

            CreateMap<City, CreateCityDto>().ReverseMap();
            CreateMap<City, UpdateCityDto>().ReverseMap();
            CreateMap<City, ResultCityDto>().ReverseMap();
            CreateMap<City, GetByIdCityDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();
        }
    }
}
