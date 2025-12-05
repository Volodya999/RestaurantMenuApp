using Domain.Entities.Input;

namespace RestaurantMenuApp.Models.Input
{
    public class DishAPI
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
