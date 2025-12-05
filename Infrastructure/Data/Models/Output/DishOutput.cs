using Infrastructure.Data.Models.Input;

namespace Infrastructure.Data.Models
{
    public class DishOutput
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
