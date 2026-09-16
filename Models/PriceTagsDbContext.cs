using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

// https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/
// https://learn.microsoft.com/en-us/ef/core/cli/dotnet#dotnet-ef-dbcontext-scaffold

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

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:PriceTagsDb");

    // https://learn.microsoft.com/en-us/ef/ef6/modeling/code-first/fluent/types-and-properties
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/foreign-and-principal-keys

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // d — dependent (залежна сутність, містить Foreign Key)
        // p — principal (головна сутність, містить Primary Key)

        // Зв'язки "один до багатьох"

        modelBuilder.Entity<Address>()
            .HasOne(d => d.IdCityNavigation)
            .WithMany(p => p.Addresses)
            .HasForeignKey(d => d.IdCity)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Address_City");
        // https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.deletebehavior
        // https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete
        modelBuilder.Entity<City>()
            .HasOne(d => d.IdRegionNavigation)
            .WithMany(p => p.Cities)
            .HasConstraintName("FK_City_Region");

        modelBuilder.Entity<Delivery>()
            .HasOne(d => d.IdProductNavigation)
            .WithMany(p => p.Deliveries)
            .HasConstraintName("FK_Delivery_Product");

        modelBuilder.Entity<Delivery>()
            .HasOne(d => d.IdSupplierNavigation)
            .WithMany(p => p.Deliveries)
            .HasConstraintName("FK_Delivery_Supplier");

        modelBuilder.Entity<Producer>()
            .HasOne(d => d.IdAddressNavigation)
            .WithMany(p => p.Producers)
            .HasConstraintName("FK_Producer_Address");

        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdCategoryNavigation)
            .WithMany(p => p.Products)
            .HasConstraintName("FK_Product_Category");

        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdDiscountNavigation)
            .WithMany(p => p.Products)
            .HasConstraintName("FK_Product_Discount");

        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdOrderingNavigation)
            .WithMany(p => p.Products)
            .HasConstraintName("FK_Product_Ordering");

        modelBuilder.Entity<Product>()
            .HasOne(d => d.IdProducerNavigation)
            .WithMany(p => p.Products)
            .HasConstraintName("FK_Product_Producer");

        modelBuilder.Entity<Region>()
            .HasOne(d => d.IdCountryNavigation)
            .WithMany(p => p.Regions)
            .HasConstraintName("FK_Region_Country");

        modelBuilder.Entity<Supplier>()
            .HasOne(d => d.IdAddressNavigation)
            .WithMany(p => p.Suppliers)
            .HasConstraintName("FK_Supplier_Address");

        modelBuilder.Entity<Warranty>()
            .HasOne(d => d.IdProductNavigation)
            .WithMany(p => p.Warranties)
            .HasConstraintName("FK_Warranty_Product");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
