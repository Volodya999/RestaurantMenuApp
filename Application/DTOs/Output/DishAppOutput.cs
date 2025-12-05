using Application.DTOs.Input;

namespace Application.DTOs.Output
{
    public class DishAppOutput
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
