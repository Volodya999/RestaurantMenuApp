namespace Domain.Entities.Output
{
    public class DishIngredientOutput
    {
        public int DishId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
    }
}
