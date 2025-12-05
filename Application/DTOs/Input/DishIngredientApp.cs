using Application.DTOs.Output;

namespace Application.DTOs.Input
{
    public class DishIngredientApp
    {
        public int DishId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
    }
}
