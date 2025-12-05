using Domain.Entities.Input;

namespace Infrastructure.Data.Models.Input
{
    public class Dish
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
