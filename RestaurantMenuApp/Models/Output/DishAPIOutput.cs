namespace RestaurantMenuApp.Models.Output
{
    public class DishAPIOutput
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
