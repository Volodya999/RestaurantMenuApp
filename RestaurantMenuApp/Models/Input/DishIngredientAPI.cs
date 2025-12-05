using Domain.Entities.Input;

namespace RestaurantMenuApp.Models.Input
{
    public class DishIngredientAPI
    {
        public int DishId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
    }
}
