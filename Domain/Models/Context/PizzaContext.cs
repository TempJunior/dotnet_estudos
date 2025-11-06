using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkExamples.Domain.Models.Context;

public class PizzaContext : DbContext
{
    public PizzaContext(DbContextOptions<PizzaContext> options)
        : base(options)
    {
    }
    
    public DbSet<Pizza> Pizzas { get; set; }
}