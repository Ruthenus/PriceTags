using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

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

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<Discount> Discounts { get; set; }

    public virtual DbSet<Ordering> Orderings { get; set; }

    public virtual DbSet<Producer> Producers { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Warranty> Warranties { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:PriceTagsDb");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasOne(d => d.IdCityNavigation).WithMany(p => p.Addresses).HasConstraintName("FK_Address_City");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasOne(d => d.IdRegionNavigation).WithMany(p => p.Cities).HasConstraintName("FK_City_Region");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasOne(d => d.IdProductNavigation).WithMany(p => p.Deliveries).HasConstraintName("FK_Delivery_Product");

            entity.HasOne(d => d.IdSupplierNavigation).WithMany(p => p.Deliveries).HasConstraintName("FK_Delivery_Supplier");
        });

        modelBuilder.Entity<Producer>(entity =>
        {
            entity.HasOne(d => d.IdAddressNavigation).WithMany(p => p.Producers).HasConstraintName("FK_Producer_Address");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Products).HasConstraintName("FK_Product_Category");

            entity.HasOne(d => d.IdDiscountNavigation).WithMany(p => p.Products).HasConstraintName("FK_Product_Discount");

            entity.HasOne(d => d.IdOrderingNavigation).WithMany(p => p.Products).HasConstraintName("FK_Product_Ordering");

            entity.HasOne(d => d.IdProducerNavigation).WithMany(p => p.Products).HasConstraintName("FK_Product_Producer");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasOne(d => d.IdCountryNavigation).WithMany(p => p.Regions).HasConstraintName("FK_Region_Country");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasOne(d => d.IdAddressNavigation).WithMany(p => p.Suppliers).HasConstraintName("FK_Supplier_Address");
        });

        modelBuilder.Entity<Warranty>(entity =>
        {
            entity.HasOne(d => d.IdProductNavigation).WithMany(p => p.Warranties).HasConstraintName("FK_Warranty_Product");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
