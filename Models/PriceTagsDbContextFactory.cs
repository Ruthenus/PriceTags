using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PriceTags.Models;

// Фабрика для інструментів проєктування EF Core
// (наприклад, dotnet ef migrations / database update),
// коли DbContext створюється поза життєвим циклом хоста з Program.cs.
// https://learn.microsoft.com/en-us/ef/core/cli/dbcontext-creation#from-a-design-time-factory
// https://learn.microsoft.com/en-us/ef/core/api/microsoft.entityframeworkcore.design.idesigntimeDbContextFactory-1
public class PriceTagsDbContextFactory :
    IDesignTimeDbContextFactory<PriceTagsDbContext>
{
    // Викликається інструментами EF Core; args тут не використовуються.
    public PriceTagsDbContext CreateDbContext(string[] args)
    {
        // Завантажує налаштування з User Secrets для роботи EF Core під час міграцій.
        // https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<PriceTagsDbContextFactory>()
            .Build();

        // Явно вимагаємо рядок підключення, щоб міграції не запускалися з
        // порожнім налаштуванням.
        var connectionString = configuration.GetConnectionString("PriceTagsDb")
            ?? throw new InvalidOperationException("Рядок підключення не " +
            "знайдено в User Secrets.");

        // Налаштовуємо провайдер SQL Server без залежності від
        // Scoped-контейнера застосунку.
        // https://learn.microsoft.com/en-us/ef/core/api/microsoft.entityframeworkcore.dbcontextoptionsbuilder-1
        var optionsBuilder = new DbContextOptionsBuilder<PriceTagsDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new PriceTagsDbContext(optionsBuilder.Options);
    }
}