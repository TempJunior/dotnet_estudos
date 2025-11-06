using EntityFrameworkExamples.Domain.Models.Context;

namespace EntityFrameworkExamples.Domain.resources.Repository;

public class PizzaRepository
{
    private readonly PizzaContext _context;

    public PizzaRepository(PizzaContext context)
    {
        _context = context;
    }
}