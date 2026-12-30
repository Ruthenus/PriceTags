namespace PriceTags.Repositories;

// Контракт CRUD. Збереження — у Unit of Work, не тут.
// https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/generics/
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/where-clause
// https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1
// https://learn.microsoft.com/en-us/ef/core/saving/
public interface IRepository<T> where T: class
{
    void Add(T entity);
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    void Update(T entity);
    void Delete(int id);
}