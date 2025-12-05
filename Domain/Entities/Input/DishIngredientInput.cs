using Domain.Entities.Output;

namespace Domain.Entities.Input
{
    public class DishIngredientInput
    {
        public int DishId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
    }
}
