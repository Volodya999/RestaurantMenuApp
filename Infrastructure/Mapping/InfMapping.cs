using AutoMapper;
using Domain.Entities.Input;
using Infrastructure.Data.Models.Input;

namespace Infrastructure.Mapping
{
    public class InfMapping : Profile
    {
        public InfMapping()
        {
            CreateMap<DishInput, Dish>().ReverseMap();
            CreateMap<CategoryInput, Category>().ReverseMap();
            CreateMap<IngredientInput, Ingredient>().ReverseMap();
            CreateMap<Domain.Entities.Output.IngredientOutput, Ingredient>().ReverseMap();
            CreateMap<DishIngredientInput, DishIngredient>().ReverseMap();
          //  CreateMap<DishIngredientInput, DishIngredient>().ReverseMap();
        }
    }
}
