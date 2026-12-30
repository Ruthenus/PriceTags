using Microsoft.Extensions.Logging;
using PriceTags.Models;
using PriceTags.Repositories;

namespace PriceTags.UnitOfWork;

// Координує репозиторії, збереження змін та транзакції в межах одного DbContext.
// https://learn.microsoft.com/en-us/ef/core/saving/basic
// https://learn.microsoft.com/en-us/ef/core/saving/transactions
// https://learn.microsoft.com/en-us/ef/core/api/microsoft.entityframeworkcore.infrastructure.databasefacade
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/null-coalescing-operator
public class UnitOfWork : IUnitOfWork
{
    private readonly PriceTagsDbContext _context;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<UnitOfWork> _logger;

    // Контекст і фабрика логерів зберігаються на час життя одиниці роботи.
    public UnitOfWork(PriceTagsDbContext context, ILoggerFactory loggerFactory)
    {
        _context = context;
        _loggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<UnitOfWork>();
    }

    // Лінива ініціалізація репозиторіїв: екземпляр створюється
    // лише при першому зверненні.
    private AddressRepository? _addresses;
    public AddressRepository Addresses =>
        _addresses ??= new AddressRepository(_context, _loggerFactory);

    private CategoryRepository? _categories;
    public CategoryRepository Categories =>
        _categories ??= new CategoryRepository(_context, _loggerFactory);

    private CertificateRepository? _certificates;
    public CertificateRepository Certificates =>
        _certificates ??= new CertificateRepository(_context, _loggerFactory);

    private CityRepository? _cities;
    public CityRepository Cities =>
        _cities ??= new CityRepository(_context, _loggerFactory);

    private CountryRepository? _countries;
    public CountryRepository Countries =>
        _countries ??= new CountryRepository(_context, _loggerFactory);

    private DeliveryRepository? _deliveries;
    public DeliveryRepository Deliveries =>
        _deliveries ??= new DeliveryRepository(_context, _loggerFactory);

    private DiscountRepository? _discounts;
    public DiscountRepository Discounts =>
        _discounts ??= new DiscountRepository(_context, _loggerFactory);

    private LabelRepository? _labels;
    public LabelRepository Labels =>
        _labels ??= new LabelRepository(_context, _loggerFactory);

    private MarketRepository? _markets;
    public MarketRepository Markets =>
        _markets ??= new MarketRepository(_context, _loggerFactory);

    private OrderingRepository? _orderings;
    public OrderingRepository Orderings =>
        _orderings ??= new OrderingRepository(_context, _loggerFactory);

    private ProducerRepository? _producers;
    public ProducerRepository Producers =>
        _producers ??= new ProducerRepository(_context, _loggerFactory);

    private ProductRepository? _products;
    public ProductRepository Products =>
        _products ??= new ProductRepository(_context, _loggerFactory);

    private RegionRepository? _regions;
    public RegionRepository Regions =>
        _regions ??= new RegionRepository(_context, _loggerFactory);

    private ServiceRepository? _services;
    public ServiceRepository Services =>
        _services ??= new ServiceRepository(_context, _loggerFactory);

    private StandardRepository? _standards;
    public StandardRepository Standards =>
        _standards ??= new StandardRepository(_context, _loggerFactory);

    private SupplierRepository? _suppliers;
    public SupplierRepository Suppliers =>
        _suppliers ??= new SupplierRepository(_context, _loggerFactory);

    private WarrantyRepository? _warranties;
    public WarrantyRepository Warranties =>
        _warranties ??= new WarrantyRepository(_context, _loggerFactory);

    // Фіксує всі накопичені зміни в БД одним викликом SaveChanges.
    public int Save()
    {
        var count = _context.SaveChanges();
        _logger.LogInformation("SaveChanges: {Count} записів", count);
        return count;
    }

    // Кілька дій репозиторіїв — один коміт або відкат
    // (за винятку — автоматичний dispose tx).
    public void ExecuteInTransaction(Action action)
    {
        using var tx = _context.Database.BeginTransaction();
        action();
        Save();
        tx.Commit();
        _logger.LogInformation("Транзакцію зафіксовано");
    }
}