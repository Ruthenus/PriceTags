using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

// Базова реалізація CRUD для будь-якої сутності з int Id.
// https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbset-1.find
// https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbset-1.add
// https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbset-1.update
// https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbset-1.remove
// https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext.set
// https://learn.microsoft.com/en-us/ef/core/querying/
// https://learn.microsoft.com/en-us/ef/core/saving/basic
// https://learn.microsoft.com/en-us/dotnet/core/extensions/logging
// https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.iloggerfactory
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/where-clause
// https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly PriceTagsDbContext Context;
    protected readonly DbSet<T> Set;
    private readonly ILogger _logger;

    public Repository(PriceTagsDbContext context, ILoggerFactory loggerFactory)
    {
        Context = context;
        Set = context.Set<T>();
        _logger = loggerFactory.CreateLogger(GetType());
    }

    public void Add(T entity)
    {
        Set.Add(entity);
        _logger.LogInformation("Add {Entity}", typeof(T).Name);
    }

    public IReadOnlyList<T> GetAll()
    {
        var items = Set.ToList();
        _logger.LogInformation("GetAll {Entity}: {Count}", typeof(T).Name, 
            items.Count);
        return items;
    }

    public T? GetById(int id)
    {
        var item = Set.Find(id);
        _logger.LogInformation("GetById {Entity} {Id}: {Found}",
            typeof(T).Name, id, item is not null);
        return item;
    }

    public void Update(T entity)
    {
        Set.Update(entity);
        _logger.LogInformation("Update {Entity}", typeof(T).Name);
    }

    public void Delete(int id)
    {
        var entity = Set.Find(id);
        if (entity is null)
        {
            _logger.LogWarning("Delete {Entity} {Id}: не знайдено", 
                typeof(T).Name, id);
            return;
        }

        Set.Remove(entity);
        _logger.LogInformation("Delete {Entity} {Id}", typeof(T).Name, id);
    }
}