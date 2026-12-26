using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PriceTags.Models;

// Фабрика для design-time операцій (міграції, scaffolding)
// https://learn.microsoft.com/en-us/ef/core/cli/dbcontext-creation

public class PriceTagsDbContextFactory : 
    IDesignTimeDbContextFactory<PriceTagsDbContext>
{
    public PriceTagsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PriceTagsDbContext>();
        optionsBuilder.UseSqlServer(
            @"Server=WOLF\MSSQLSERVER01;Database=PriceTagsDb;
            Trusted_Connection=True;TrustServerCertificate=True");

        return new PriceTagsDbContext(optionsBuilder.Options);
    }
}