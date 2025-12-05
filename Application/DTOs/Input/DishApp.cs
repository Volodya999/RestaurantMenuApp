using Domain.Entities.Input;

namespace Application.DTOs.Input
{
    public class DishApp
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
