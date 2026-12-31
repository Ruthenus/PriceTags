using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PriceTags.Models;
using PriceTags.UnitOfWork;
using PriceTags.Seed;

// Точка входу консольного застосунку з Dependency Injection та Generic Host.
// https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host
// https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection
// https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines
// https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-strings

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Generic Host налаштовує конфігурацію, логування та Dependency Injection (DI).
var builder = Host.CreateApplicationBuilder(args);

// Явно підключаємо User Secrets (незалежно від середовища):
// https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets
builder.Configuration.AddUserSecrets<Program>();

var connectionString = builder.Configuration.GetConnectionString("PriceTagsDb")
    ?? throw new InvalidOperationException("Рядок підключення PriceTagsDb не знайдено.");

builder.Services.AddDbContext<PriceTagsDbContext>(options =>
    options.UseSqlServer(connectionString));

// Scoped: один екземпляр UnitOfWork у межах одного scope. DbContext також
// Scoped, тому репозиторії можуть використовувати спільний контекст.
// https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Створює Host. using var забезпечує звільнення ресурсів після завершення роботи.
// https://learn.microsoft.com/en-us/dotnet/api/system.idisposable
using var host = builder.Build();

// Створює scope для роботи зі Scoped-сервісами в консольному застосунку.
using var scope = host.Services.CreateScope();

// Отримує UnitOfWork із DI-контейнера.
// Якщо сервіс не зареєстрований, GetRequiredService викличе виняток.
var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

// Отримує всі товари через репозиторій Products.
// var products = uow.Products.GetAll();
// Console.WriteLine($"Товарів у базі: {products.Count}");
ElectricalCatalogSeeder.SeedIfEmpty(uow);
ElectricalCatalogSeeder.DemonstrateCrud(uow);