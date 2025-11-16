using SimpleInventory.Domain.Entities;
using SimpleInventory.Infrastructure.Data;

namespace SimpleInventory.Infrastructure.Repositories;

public class ProductRepository : RepositoryBase<Product>
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }
}
