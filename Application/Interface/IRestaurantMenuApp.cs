using Application.DTOs.Input;
using Application.DTOs.Output;
using Domain.Entities.Input;

namespace Application.Interface
{
    public interface IRestaurantMenuApp
    {
        Task<DishApp> AddNewDish(DishApp dishDTOs);
        Task<IngredientApp> AddIngredient(IngredientApp ingredientApp);
        Task<List<IngredientAppOutput>> GetIngredient();
        Task<List<DishIngredientApp>> GetCostPrice(int DishId);
        Task<CategoryApp> AddCategory(CategoryApp categoryapp);
        Task<DishIngredientApp> AddDishIngredients(DishIngredientApp dishIngredientApp);
    }
}
