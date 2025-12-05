using Application.DTOs.Input;
using Application.DTOs.Output;
using AutoMapper;
using RestaurantMenuApp.Models.Input;

namespace RestaurantMenuApp.Mapping
{
    public class RestaurantMenuAppMapping : Profile
    {
        public RestaurantMenuAppMapping()
        {
            CreateMap<DishApp, DishAPI>().ReverseMap();
            CreateMap<CategoryApp, CategoryAPI>().ReverseMap();
            CreateMap<IngredientAPI, IngredientApp>().ReverseMap();
            CreateMap<DishIngredientAPI, DishIngredientApp>().ReverseMap();
        }
    }
}
