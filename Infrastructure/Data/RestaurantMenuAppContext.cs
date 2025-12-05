using Infrastructure.Data.Models.Input;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class RestaurantMenuAppContext : DbContext
    {
        public RestaurantMenuAppContext(DbContextOptions<RestaurantMenuAppContext> options) : base(options)
        {

        }
        public DbSet<Dish> Dish { get; set; }
        public DbSet<DishIngredient> DishIngredient { get; set; }
        public DbSet<Ingredient> Ingredient { get; set; }
        public DbSet<Category> Category { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
