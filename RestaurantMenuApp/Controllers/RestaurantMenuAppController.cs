using Application.DTOs.Input;
using Application.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RestaurantMenuApp.Models.Input;

namespace RestaurantMenuApp.Controllers
{
    [ApiController]
    [Route("controller")]
    public class RestaurantMenuAppController : Controller
    {
        private readonly IRestaurantMenuApp _restaurantMenuApp;
        private readonly IMapper _mapper;
        public RestaurantMenuAppController(IRestaurantMenuApp restaurantMenuApp, IMapper mapper)
        {
            _restaurantMenuApp = restaurantMenuApp;
            _mapper = mapper;   
        }
        [HttpPost("AddNewDish")]
        public async Task<IActionResult> Add(DishAPI dishAPIInput)  
        {
            try
            {
                var dishes = _mapper.Map<DishApp>(dishAPIInput);
                await _restaurantMenuApp.AddNewDish(dishes);
                return Ok(dishAPIInput);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost("AddNewIngredients")]
        public async Task<IActionResult> AddIng(IngredientAPI ingredientAPIInput)
        {
            try
            {
                var ingredients = _mapper.Map<IngredientApp>(ingredientAPIInput);
                await _restaurantMenuApp.AddIngredient(ingredients);
                return Ok(ingredients);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("GetIngredients")]
        public async Task<IActionResult> GetIng()
        {
            try
            {
                var ingredients = await _restaurantMenuApp.GetIngredient();
                return Ok(ingredients);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost("AddCategories")]
        public async Task<IActionResult> AddCategory(CategoryAPI categoryAPI)
        {
            try
            {
                var category = _mapper.Map<CategoryApp>(categoryAPI);
                await _restaurantMenuApp.AddCategory(category);
                return Ok(category);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost("AddDishIngredients")]
        public async Task<IActionResult> AddDishIngredients(DishIngredientAPI dishIngredientAPI)
        {
            try
            {
                var dishingredients = _mapper.Map<DishIngredientApp>(dishIngredientAPI);
                await _restaurantMenuApp.AddDishIngredients(dishingredients);
                return Ok(dishingredients);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("GetDishIngredientsById")]
        public async Task<List<DishIngredientApp>> GetDishIngredientsById(int DishId)
        {
            try
            {
                var dishingredients =  await _restaurantMenuApp.GetCostPrice(DishId);
                return _mapper.Map<List<DishIngredientApp>>(dishingredients);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
