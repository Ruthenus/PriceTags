using PriceTags.Repositories;

namespace PriceTags.UnitOfWork;

// Одна одиниця роботи: кілька репозиторіїв, одне збереження.
// https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions/getting-started-with-ef-5-using-mvc-4/implementing-the-repository-and-unit-of-work-patterns-in-an-asp-net-mvc-application
// https://learn.microsoft.com/en-us/dotnet/api/system.idisposable1
public interface IUnitOfWork
{
    // Репозиторії доменних сутностей (доступ безпосередньо до DbContext приховано).
    AddressRepository Addresses { get; }
    CategoryRepository Categories { get; }
    CertificateRepository Certificates { get; }
    CityRepository Cities { get; }
    CountryRepository Countries { get; }
    DeliveryRepository Deliveries { get; }
    DiscountRepository Discounts { get; }
    LabelRepository Labels { get; }
    MarketRepository Markets { get; }
    OrderingRepository Orderings { get; }
    ProducerRepository Producers { get; }
    ProductRepository Products { get; }
    RegionRepository Regions { get; }
    ServiceRepository Services { get; }
    StandardRepository Standards { get; }
    SupplierRepository Suppliers { get; }
    WarrantyRepository Warranties { get; }

    // Повертає кількість змінених записів у БД.
    int Save();

    // Виконує делегат у межах явно відкритої транзакції.
    void ExecuteInTransaction(Action action);
}