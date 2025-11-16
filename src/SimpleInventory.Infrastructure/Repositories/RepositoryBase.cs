using Microsoft.EntityFrameworkCore;
using SimpleInventory.Domain.Interfaces;
using SimpleInventory.Infrastructure.Data;
using System.Linq.Expressions;

namespace SimpleInventory.Infrastructure.Repositories;

public class RepositoryBase<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext context;
    private readonly DbSet<T> dbset;

    public RepositoryBase(ApplicationDbContext context)
    {
        this.context = context;
        dbset = this.context.Set<T>();
    }
    public async Task AddAsync(T entity) => await dbset.AddAsync(entity);

    public void Update(T entity) =>  dbset.Update(entity);

    public void Delete(T entity) => dbset.Remove(entity);

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) 
        => await dbset.Where(predicate).ToListAsync();

    public async Task<T?> GetByIdAsync(int id) => await dbset.FindAsync(id);
    public async Task<IEnumerable<T>> GetAllAsync() => await dbset.ToListAsync();

    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}
