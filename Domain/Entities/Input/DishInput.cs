using Domain.Entities.Output;

namespace Domain.Entities.Input
{
    public class DishInput
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal SalePrice { get; set; }
        public int CategoryId { get; set; }
    }
}
