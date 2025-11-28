using Microsoft.EntityFrameworkCore;

class PizzaDb : DbContext
{
    public PizzaDb(DbContextOptions options) : base(options) { }
    public DbSet<PizzaStore.InMemory.Pizza> Pizzas { get; set; } = null!;
}
