using Application.DTOs.Input;
using Application.DTOs.Output;
using AutoMapper;
using Domain.Entities.Input;
using Domain.Entities.Output;

namespace Application.Mapping
{
    public class AppProfile : Profile
    {
        public AppProfile()
        {
            CreateMap<DishApp, DishInput>().ReverseMap();
            CreateMap<CategoryApp,  CategoryInput>().ReverseMap();
            CreateMap<DishIngredientApp, DishIngredientInput>().ReverseMap();
            CreateMap<IngredientApp, IngredientInput>().ReverseMap();
            CreateMap<IngredientAppOutput,IngredientOutput>().ReverseMap();
            CreateMap<DishIngredientApp, DishIngredientInput>().ReverseMap();
            //CreateMap<DishIngredientApp, DishIngredientInput>().ReverseMap();
        }
    }
}
