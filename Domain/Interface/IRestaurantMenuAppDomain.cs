using Domain.Entities.Input;
using Domain.Entities.Output;

namespace Domain.Interface
{
    public interface IRestaurantMenuAppDomain
    {
        Task<DishInput> AddNewDish(DishInput dishInput);
        Task<IngredientInput> AddIngredient(IngredientInput ingredientInput);
        Task<List<IngredientOutput>> GetIngredients();
        Task<List<DishIngredientInput>> GetCostPrice(int DishId);
        Task<CategoryInput> AddCategory(CategoryInput categoryInput);
        Task<DishIngredientInput> AddDishIngredients(DishIngredientInput dishIngredientInput);

    }
}
