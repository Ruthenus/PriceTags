using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

// Документація з scaffolding та CLI
// https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/
// https://learn.microsoft.com/en-us/ef/core/cli/dotnet#dotnet-ef-dbcontext-scaffold

// Контекст бази даних та конфігурація моделі EF Core
// https://learn.microsoft.com/en-us/ef/core/modeling/

namespace PriceTags.Models;

public partial class PriceTagsDbContext : DbContext
{
    public PriceTagsDbContext()
    {
    }

    public PriceTagsDbContext(DbContextOptions<PriceTagsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Certificate> Certificates { get; set; }
    public virtual DbSet<City> Cities { get; set; }
    public virtual DbSet<Country> Countries { get; set; }
    public virtual DbSet<Delivery> Deliveries { get; set; }
    public virtual DbSet<Discount> Discounts { get; set; }
    public virtual DbSet<Label> Labels { get; set; }
    public virtual DbSet<Market> Markets { get; set; }
    public virtual DbSet<Ordering> Orderings { get; set; }
    public virtual DbSet<Producer> Producers { get; set; }
    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<Region> Regions { get; set; }
    public virtual DbSet<Service> Services { get; set; }
    public virtual DbSet<Standard> Standards { get; set; }
    public virtual DbSet<Supplier> Suppliers { get; set; }
    public virtual DbSet<Warranty> Warranties { get; set; }


    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    => optionsBuilder.UseSqlServer("Name=ConnectionStrings:PriceTagsDb");
    // OnConfiguring закоментовано, бо рядок підключення
    // задається через IDesignTimeDbContextFactory


    // https://learn.microsoft.com/en-us/ef/ef6/modeling/code-first/fluent/types-and-properties
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/foreign-and-principal-keys

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // d — dependent (залежна сутність, містить Foreign Key)
        // p — principal (головна сутність, містить Primary Key)

        // Зв'язки "один до багатьох" (1:N) з контролем видалення
        // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many

        // Address -> City (обов'язковий, заборона видалення)
        modelBuilder.Entity<Address>()
            .HasOne(d => d.IdCityNavigation)
            .WithMany(p => p.Addresses)
            .HasForeignKey(d => d.IdCity)
            .OnDelete(DeleteBehavior.Restrict)  // ON DELETE NO ACTION
            // Заборона видалення батьківського запису, якщо є дочірні
            // Каскадне видалення не відбувається
            .HasConstraintName("FK_Address_City");
        // https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.deletebehavior
        // https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete

        // City -> Region
        modelBuilder.Entity<City>()
            .HasOne(d => d.IdRegionNavigation)
            .WithMany(p => p.Cities)
            .HasForeignKey(d => d.IdRegion)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_City_Region");

        // Delivery -> Product (каскадне видалення поставок разом із товаром)
        modelBuilder.Entity<Delivery>()
            .HasOne(d => d.IdProductNavigation)
            .WithMany(p => p.Deliveries)
            .HasForeignKey(d => d.IdProduct)
            .OnDelete(DeleteBehavior.Cascade)
            // автоматично видаляє дочірні записи
            .HasConstraintName("FK_Delivery_Product");

        // Delivery -> Supplier
        modelBuilder.Entity<Delivery>()
            .HasOne(d => d.IdSupplierNavigation)
            .WithMany(p => p.Deliveries)
            .HasForeignKey(d => d.IdSupplier)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Delivery_Supplier");

        // Product -> Category
        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdCategoryNavigation)
            .WithMany(p => p.Products)
            .HasForeignKey(d => d.IdCategory)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Product_Category");

        // Product -> Discount (необов'язковий, встановлення NULL при видаленні)
        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdDiscountNavigation)
            .WithMany(p => p.Products)
            .HasForeignKey(d => d.IdDiscount)
            .OnDelete(DeleteBehavior.SetNull)
            // встановлює зовнішній ключ у NULL
            // знижка зникла — просто прибираємо посилання
            .HasConstraintName("FK_Product_Discount");

        // Product -> Ordering (необов'язковий)
        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdOrderingNavigation)
            .WithMany(p => p.Products)
            .HasForeignKey(d => d.IdOrdering)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_Product_Ordering");

        // Product -> Producer
        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdProducerNavigation)
            .WithMany(p => p.Products)
            .HasForeignKey(d => d.IdProducer)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Product_Producer");

        // Region -> Country
        modelBuilder.Entity<Region>()
            .HasOne(d => d.IdCountryNavigation)
            .WithMany(p => p.Regions)
            .HasForeignKey(d => d.IdCountry)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Region_Country");

        // Warranty -> Product (каскадне видалення)
        modelBuilder.Entity<Warranty>()
            .HasOne(d => d.IdProductNavigation)
            .WithMany(p => p.Warranties)
            .HasForeignKey(d => d.IdProduct)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Warranty_Product");

        // Зв'язки "багато до багатьох" (M:N)
        // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many

        // Product <-> Label
        modelBuilder.Entity<Product>()
            .HasMany(p => p.Labels)      // p — Product
            .WithMany(l => l.Products)   // l — Label
            .UsingEntity(j => j.ToTable("ProductLabel"));
        // j – Join Table (проміжна таблиця)

        // Producer <-> Address
        modelBuilder.Entity<Producer>()
            .HasMany(p => p.Addresses)   // p — Producer
            .WithMany(a => a.Producers)  // a — Address
            .UsingEntity(j => j.ToTable("ProducerAddress"));

        // Supplier <-> Address
        modelBuilder.Entity<Supplier>()
            .HasMany(s => s.Addresses)   // s — Supplier
            .WithMany(a => a.Suppliers)  // a — Address
            .UsingEntity(j => j.ToTable("SupplierAddress"));

        // Producer <-> Certificate
        modelBuilder.Entity<Producer>()
            .HasMany(p => p.Certificates)  // p — Producer
            .WithMany(c => c.Producers)    // c — Certificate
            .UsingEntity(j => j.ToTable("ProducerCertificate"));

        // Supplier <-> Service
        modelBuilder.Entity<Supplier>()
            .HasMany(s => s.Services)      // s — Supplier
            .WithMany(sv => sv.Suppliers)  // sv — Service
            .UsingEntity(j => j.ToTable("SupplierService"));

        // Category <-> Standard
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Standards)      // c — Category
            .WithMany(st => st.Categories)  // st — Standard
            .UsingEntity(j => j.ToTable("CategoryStandard"));

        // Country <-> Market
        modelBuilder.Entity<Country>()
            .HasMany(c => c.Markets)      // c — Country
            .WithMany(m => m.Countries)   // m — Market
            .UsingEntity(j => j.ToTable("CountryMarket"));

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
