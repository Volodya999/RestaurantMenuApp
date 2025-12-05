using AutoMapper;
using Domain.Entities.Input;
using Domain.Interface;
using Infrastructure.Data;
using Infrastructure.Data.Models.Input;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RestaurantMenuAppRepositories : IRestaurantMenuAppDomain
    {
        private readonly IMapper _mapper;
        private readonly RestaurantMenuAppContext _restaurantMenuAppContext;

        public RestaurantMenuAppRepositories(IMapper mapper,RestaurantMenuAppContext restaurantMenuAppContext)
        {
            _mapper = mapper;
            _restaurantMenuAppContext = restaurantMenuAppContext;
        }
        public async Task<DishInput> AddNewDish(DishInput dishInput)
        {
            try
            {
                var dish = _mapper.Map<Dish>(dishInput);
                var dishes = await _restaurantMenuAppContext.Dish.AddAsync(dish);
                _restaurantMenuAppContext.SaveChanges();
                return new DishInput();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<IngredientInput> AddIngredient(IngredientInput ingredientInput)
        {
            try
            {
                var ingredient = _mapper.Map<Ingredient>(ingredientInput);
                var ingredients = await _restaurantMenuAppContext.Ingredient.AddAsync(ingredient);
                _restaurantMenuAppContext.SaveChanges();
                return new IngredientInput();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<Domain.Entities.Output.IngredientOutput>> GetIngredients()
        {
            try
            {
                var ingoutput = await _restaurantMenuAppContext.Ingredient.ToListAsync();
                return _mapper.Map<List<Domain.Entities.Output.IngredientOutput>>(ingoutput);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<CategoryInput> AddCategory(CategoryInput categoryInput)
        {
            try
            {
                var categories = _mapper.Map<Category>(categoryInput);
                var category = await _restaurantMenuAppContext.Category.AddAsync(categories);
                _restaurantMenuAppContext.SaveChanges();
                return new CategoryInput();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<DishIngredientInput> AddDishIngredients(DishIngredientInput dishIngredientInput)
        {
            try
            {
                var dishIngredients = _mapper.Map<DishIngredient>(dishIngredientInput);
                var dishingredients = await _restaurantMenuAppContext.DishIngredient.AddAsync(dishIngredients);
                _restaurantMenuAppContext.SaveChanges();
                return new DishIngredientInput();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<DishIngredientInput>> GetCostPrice(int DishId)
        {
            try
            {
                var ing = await _restaurantMenuAppContext.DishIngredient.Where(x=>x.DishId == DishId).ToListAsync();
                return _mapper.Map<List<DishIngredientInput>>(ing);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
