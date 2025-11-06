using EntityFrameworkExamples.Domain.Models;
using EntityFrameworkExamples.Domain.Models.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace EntityFrameworkExamples;

public class Program
{
    public static void Main(string[] args)
    {
        string _connectionString = "Data Source=127.0.0.1,1433;Initial Catalog=Master;User ID=sa;Password=Joselito@157;TrustServerCertificate=True";
        var builder = WebApplication.CreateBuilder();
        // var connectionString = builder.Configuration.GetConnectionString(_connectionString);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddDbContext<PizzaContext>(options =>
        {
            options.UseSqlServer(_connectionString);
        });
        builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Entity Framework API",
                    Description = "Entity Framework API Documentation",
                    Version = "v1" }); 
            });
        
        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<PizzaContext>();
            // Esta linha executa o CREATE TABLE para todos os modelos que ainda não existem
            context.Database.EnsureCreated(); 
        }
        
        
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Entity Framework API v1");
        });
        
        
        app.MapGet("/", () => "Hello World!");
        app.MapGet("/pizzas", async (PizzaContext context) => await context.Pizzas.ToListAsync());
        app.MapPost("/pizza", async (PizzaContext context, Pizza pizza) =>
        {
            await context.Pizzas.AddAsync(pizza);
            await context.SaveChangesAsync();
            return Results.Created($"/pizza/{pizza.Id}", pizza);
        });
        app.MapGet("/pizza/{id}", async (PizzaContext pizza, int id) => await pizza.Pizzas.FindAsync(id));
        app.MapPut("/pizza/{id}", async (PizzaContext pizzaContext, Pizza update, int id) =>
        {
            var pizza = await pizzaContext.Pizzas.FindAsync(id);
            if (pizza is null) return Results.NotFound();
            pizza.Name = update.Name;
            pizza.Description = update.Description;
            await pizzaContext.SaveChangesAsync();
            return Results.NoContent();
        });
        app.MapDelete("/pizza/{id}", async (PizzaContext pizzaContext, int id) =>
        {
            var pizza = await pizzaContext.Pizzas.FindAsync(id);
            if (pizza is null) return Results.NotFound();
            pizzaContext.Pizzas.Remove(pizza);
            await pizzaContext.SaveChangesAsync();
            return Results.Ok();
        });
        
        app.Run();
    }
}