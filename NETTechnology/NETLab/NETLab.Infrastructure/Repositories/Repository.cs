using Microsoft.EntityFrameworkCore;
using NETLab.Common.Interfaces;

namespace NETLab.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly LibraryContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(LibraryContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public Task Update(T entity)
    {
        var entityType = _context.Model.FindEntityType(typeof(T));
        var primaryKey = entityType?.FindPrimaryKey();

        if (primaryKey == null)
            throw new InvalidOperationException("Primary key not found.");

        var keyValues = primaryKey.Properties
            .Select(p => p.PropertyInfo?.GetValue(entity))
            .ToArray();

        var tracked = _context.ChangeTracker.Entries<T>()
            .FirstOrDefault(entry =>
                primaryKey.Properties.Select((property, index) =>
                    Equals(property.PropertyInfo?.GetValue(entry.Entity),
                        keyValues[index]))
                .All(match => match));

        if (tracked != null && !ReferenceEquals(tracked.Entity, entity))
            tracked.State = EntityState.Detached;

        _dbSet.Update(entity);

        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<bool> SaveChangesAsync()
    {
        try
        {
            var result = await _context.SaveChangesAsync();
            Console.WriteLine($"Saved changes: {result}");
            return true;
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            return false;
        }
    }
}