using Application.DTOs.Input;
using Application.DTOs.Output;
using Application.Interface;
using AutoMapper;
using Domain.Entities.Input;
using Domain.Interface;

namespace Application.Services
{
    public class RestaurantMenuAppService : IRestaurantMenuApp   
    {
        private readonly IRestaurantMenuAppDomain _appDomain;
        private readonly IMapper _mapper;
        public RestaurantMenuAppService(IRestaurantMenuAppDomain menuAppDomain, IMapper mapper)
        {
            _appDomain = menuAppDomain;
            _mapper = mapper;
        }
        public async Task<DishApp> AddNewDish(DishApp dishdtoinput)
        {
            try
            {
                var dishinput = _mapper.Map<DishInput>(dishdtoinput);
                var input = await _appDomain.AddNewDish(dishinput);
                return _mapper.Map<DishApp>(input);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<IngredientApp> AddIngredient(IngredientApp ingredientApp)
        {
            try
            {
                var ingredientinput = _mapper.Map<IngredientInput>(ingredientApp);
                var input = await _appDomain.AddIngredient(ingredientinput);
                return _mapper.Map<IngredientApp>(input);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<IngredientAppOutput>> GetIngredient()
        {
            try
            {
                var output = await _appDomain.GetIngredients();
                return _mapper.Map<List<IngredientAppOutput>>(output);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Task<List<decimal>> GetCostPrice(DishApp dishApp)
        {
            throw new NotImplementedException();
        }

        public async Task<CategoryApp> AddCategory(CategoryApp categoryapp)
        {
            try
            {
                var cateogories = _mapper.Map<CategoryInput>(categoryapp);
                var category = await _appDomain.AddCategory(cateogories);
                return _mapper.Map<CategoryApp>(category);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<DishIngredientApp> AddDishIngredients(DishIngredientApp dishIngredientApp)
        {
            try
            {
                var dishingredients = _mapper.Map<DishIngredientInput>(dishIngredientApp);
                var ing = await _appDomain.AddDishIngredients(dishingredients);
                return _mapper.Map<DishIngredientApp>(ing);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

         public async Task<List<DishIngredientApp>> GetCostPrice(int DishId)
         {
            try
            {
                var ing = await _appDomain.GetCostPrice(DishId);
                return _mapper.Map<List<DishIngredientApp>>(ing);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
