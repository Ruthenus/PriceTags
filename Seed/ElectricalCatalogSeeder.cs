using PriceTags.Models;
using PriceTags.UnitOfWork;

namespace PriceTags.Seed;

// Посів реальними електротехнічними позиціями та демонстрація CRUD через Unit of Work.
// Усі зміни фіксуються лише через unitOfWork.Save() або ExecuteInTransaction(), а не з окремих репозиторіїв.
// Транзакції в EF Core: https://learn.microsoft.com/en-us/ef/core/saving/transactions
// Збереження даних в EF Core: https://learn.microsoft.com/en-us/ef/core/saving/
// Зв'язки many-to-many в EF Core: https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many
// Патерн Repository і Unit of Work (Microsoft Architecture): https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions/getting-started-with-ef-5-using-mvc-4/implementing-the-repository-and-unit-of-work-patterns-in-an-asp-net-mvc-application

public static class ElectricalCatalogSeeder
{
    public static void SeedIfEmpty(IUnitOfWork unitOfWork)
    {
        // Перевіряємо наявність товарів, щоб забезпечити ідемпотентність
        // посіву при повторних запусках.
        // Запити та відстеження в EF Core: https://learn.microsoft.com/en-us/ef/core/querying/
        if (unitOfWork.Products.GetAll().Count > 0)
        {
            Console.WriteLine("База вже містить товари. Посів пропущено.");
            return;
        }

        Console.WriteLine("Посів каталогу електротехніки...");

        // Виконуємо весь посів у межах однієї транзакції: або фіксуються
        // всі таблиці, або відбувається відкат.
        // Лямбда-вирази в C#: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/lambda-expressions
        unitOfWork.ExecuteInTransaction(() =>
        {
            var countries = AddCountries(unitOfWork);
            var regions = AddRegions(unitOfWork, countries);
            var cities = AddCities(unitOfWork, regions);
            var addresses = AddAddresses(unitOfWork, cities);
            var markets = AddMarkets(unitOfWork, countries);
            var standards = AddStandards(unitOfWork);
            var categories = AddCategories(unitOfWork, standards);
            var certificates = AddCertificates(unitOfWork);
            var producers = AddProducers(unitOfWork, certificates, addresses);
            var services = AddServices(unitOfWork);
            var suppliers = AddSuppliers(unitOfWork, services, addresses);
            var labels = AddLabels(unitOfWork);
            var discounts = AddDiscounts(unitOfWork);
            var orderings = AddOrderings(unitOfWork);
            var products = AddProducts(unitOfWork, categories, producers, labels, discounts, orderings);
            AddDeliveries(unitOfWork, products, suppliers);
            AddWarranties(unitOfWork, products);

            // Відкидання значення (_), щоб явно вказати компілятору,
            // що результат створено лише для збереження в БД.
            // Discards у C#: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/discards
            _ = markets;
        });

        Console.WriteLine("Посів завершено.");
        PrintCounts(unitOfWork);
    }

    public static void DemonstrateCrud(IUnitOfWork unitOfWork)
    {
        Console.WriteLine();
        Console.WriteLine("--- CRUD через репозиторії та Unit of Work ---");

        DemonstrateLabel(unitOfWork);
        DemonstrateDiscount(unitOfWork);
        DemonstrateService(unitOfWork);
        DemonstrateProduct(unitOfWork);
        DemonstrateTransaction(unitOfWork);
    }

    private static void DemonstrateLabel(IUnitOfWork unitOfWork)
    {
        Console.WriteLine();
        Console.WriteLine("Label: Add, GetAll, GetById, Update, Delete");

        var label = new Label { Name = "Демо-мітка", ColorHex = "#336699" };
        unitOfWork.Labels.Add(label);
        unitOfWork.Save();

        var all = unitOfWork.Labels.GetAll();
        var loaded = unitOfWork.Labels.GetById(label.Id);
        Console.WriteLine($"  після Add: id={label.Id}, у таблиці {all.Count}, " +
            $"прочитано «{loaded?.Name}»");

        // Оператор null-forgiving (!) повідомляє компілятору,
        // що після Save() запис гарантовано існує.
        // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/null-forgiving
        loaded!.ColorHex = "#003366";
        unitOfWork.Labels.Update(loaded);
        unitOfWork.Save();
        var updated = unitOfWork.Labels.GetById(label.Id);
        Console.WriteLine($"  після Update: колір {updated?.ColorHex}");

        unitOfWork.Labels.Delete(label.Id);
        unitOfWork.Save();
        Console.WriteLine($"  після Delete: " +
            $"{(unitOfWork.Labels.GetById(label.Id) is null ? "запису немає" : 
            "запис лишився")}");
    }

    private static void DemonstrateDiscount(IUnitOfWork unitOfWork)
    {
        Console.WriteLine();
        Console.WriteLine("Discount: Add, GetAll, GetById, Update, Delete");

        // Суфікс f позначає літерал типу float (System.Single).
        // Числові літерали з рухомою комою: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types
        var discount = new Discount { Name = "Демо 3%", DiscountPercent = 3f };
        unitOfWork.Discounts.Add(discount);
        unitOfWork.Save();

        var all = unitOfWork.Discounts.GetAll();
        var loaded = unitOfWork.Discounts.GetById(discount.Id);
        Console.WriteLine($"  після Add: id={discount.Id}, " +
            $"у таблиці {all.Count}, {loaded?.DiscountPercent}%");

        loaded!.DiscountPercent = 4f;
        unitOfWork.Discounts.Update(loaded);
        unitOfWork.Save();
        var updated = unitOfWork.Discounts.GetById(discount.Id);
        Console.WriteLine($"  після Update: {updated?.DiscountPercent}%");

        unitOfWork.Discounts.Delete(discount.Id);
        unitOfWork.Save();
        Console.WriteLine($"  після Delete: " +
            $"{(unitOfWork.Discounts.GetById(discount.Id) is null ? 
            "запису немає" : "запис лишився")}");
    }

    private static void DemonstrateService(IUnitOfWork unitOfWork)
    {
        Console.WriteLine();
        Console.WriteLine("Service: Add, GetAll, GetById, Update, Delete");

        var service = new Service
        {
            Name = "Демо-сервіс",
            Description = "Тимчасовий запис для перевірки CRUD"
        };
        unitOfWork.Services.Add(service);
        unitOfWork.Save();

        var all = unitOfWork.Services.GetAll();
        var loaded = unitOfWork.Services.GetById(service.Id);
        Console.WriteLine($"  після Add: id={service.Id}, " +
            $"у таблиці {all.Count}, «{loaded?.Name}»");

        loaded!.Description = "Опис оновлено через репозиторій";
        unitOfWork.Services.Update(loaded);
        unitOfWork.Save();
        var updated = unitOfWork.Services.GetById(service.Id);
        Console.WriteLine($"  після Update: {updated?.Description}");

        unitOfWork.Services.Delete(service.Id);
        unitOfWork.Save();
        Console.WriteLine($"  після Delete: " +
            $"{(unitOfWork.Services.GetById(service.Id) is null ? 
            "запису немає" : "запис лишився")}");
    }

    private static void DemonstrateProduct(IUnitOfWork unitOfWork)
    {
        Console.WriteLine();
        Console.WriteLine("Product: Add, GetAll, GetById, Update, Delete");

        // Метод розширення LINQ FirstOrDefault повертає перший елемент або null, якщо збігів немає.
        // https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.firstordefault
        var category = unitOfWork.Categories.GetAll()
            .FirstOrDefault(c => c.Name == "Автоматичні вимикачі");
        var producer = unitOfWork.Producers.GetAll()
            .FirstOrDefault(p => p.Name == "Schneider Electric");
        if (category is null || producer is null)
        {
            Console.WriteLine("  Немає категорії або виробника. " +
                "Спочатку виконайте посів.");
            return;
        }

        // Для грошових сум у C# використовується decimal (суфікс m),
        // щоб уникнути похибок двійкового округлення.
        // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types
        // Прив'язка зв'язків через навігаційні властивості в EF Core: https://learn.microsoft.com/en-us/ef/core/saving/related-data
        var demo = new Product
        {
            ProductType = "CRUD-DEMO iC60N 6A",
            PriceEur = 12.40m,
            Quantity = 1,
            IdCategoryNavigation = category,
            IdProducerNavigation = producer
        };

        unitOfWork.Products.Add(demo);
        unitOfWork.Save();

        var all = unitOfWork.Products.GetAll();
        var loaded = unitOfWork.Products.GetById(demo.Id);
        Console.WriteLine($"  після Add: id={demo.Id}, " +
            $"у таблиці {all.Count}, «{loaded?.ProductType}»");

        loaded!.Quantity = 25;
        loaded.PriceEur = 11.90m;
        unitOfWork.Products.Update(loaded);
        unitOfWork.Save();
        var updated = unitOfWork.Products.GetById(demo.Id);
        Console.WriteLine($"  після Update: qty={updated!.Quantity}, " +
            $"price={updated.PriceEur}");

        unitOfWork.Products.Delete(demo.Id);
        unitOfWork.Save();
        Console.WriteLine($"  після Delete: " +
            $"{(unitOfWork.Products.GetById(demo.Id) is null ? 
            "запису немає" : "запис лишився")}");
    }

    private static void DemonstrateTransaction(IUnitOfWork unitOfWork)
    {
        Console.WriteLine();
        Console.WriteLine("Транзакція: Delivery + Warranty " +
            "одним ExecuteInTransaction");

        var product = unitOfWork.Products.GetAll()
            .FirstOrDefault(p => p.ProductType == "Acti9 iC60N 16A 1P+N");
        var supplier = unitOfWork.Suppliers.GetAll()
            .FirstOrDefault(s => s.Name == "Sonepar");
        if (product is null || supplier is null)
        {
            Console.WriteLine("  Немає товару або постачальника. " +
                "Спочатку виконайте посів.");
            return;
        }

        // DateOnly зберігає лише календарну дату без часу та часового поясу.
        // https://learn.microsoft.com/en-us/dotnet/api/system.dateonly
        var delivery = new Delivery
        {
            PriceEur = 19.50m,
            Quantity = 4,
            DateOfDelivery = new DateOnly(2026, 12, 30),
            IdProductNavigation = product,
            IdSupplierNavigation = supplier
        };
        var warranty = new Warranty
        {
            PriceEur = 0m,
            Quantity = 4,
            WarrantyEndDate = new DateOnly(2028, 12, 30),
            IdProductNavigation = product
        };

        // Обидва записи зберігаються атомарно: у разі винятку жоден
        // із них не потрапить до БД.
        // https://learn.microsoft.com/en-us/ef/core/saving/transactions
        unitOfWork.ExecuteInTransaction(() =>
        {
            unitOfWork.Deliveries.Add(delivery);
            unitOfWork.Warranties.Add(warranty);
        });

        var loadedDelivery = unitOfWork.Deliveries.GetById(delivery.Id);
        var loadedWarranty = unitOfWork.Warranties.GetById(warranty.Id);
        Console.WriteLine($"  зафіксовано разом: поставка " +
            $"{loadedDelivery?.Id}, гарантія {loadedWarranty?.Id}");

        loadedDelivery!.Quantity = 6;
        unitOfWork.Deliveries.Update(loadedDelivery);
        unitOfWork.Save();
        Console.WriteLine($"  Update поставки: " +
            $"qty={unitOfWork.Deliveries.GetById(delivery.Id)?.Quantity}");

        unitOfWork.Deliveries.Delete(delivery.Id);
        unitOfWork.Warranties.Delete(warranty.Id);
        unitOfWork.Save();
        var deliveryGone = unitOfWork.Deliveries.GetById(delivery.Id) is null;
        var warrantyGone = unitOfWork.Warranties.GetById(warranty.Id) is null;
        Console.WriteLine($"  Delete обох: поставка " +
            $"{(deliveryGone ? "видалена" : "є")}, гарантія " +
            $"{(warrantyGone ? "видалена" : "є")}");
    }

    private static void PrintCounts(IUnitOfWork unitOfWork)
    {
        Console.WriteLine();
        Console.WriteLine("Записів у таблицях:");
        Console.WriteLine($"  Country     {unitOfWork.Countries.GetAll().Count}");
        Console.WriteLine($"  Region      {unitOfWork.Regions.GetAll().Count}");
        Console.WriteLine($"  City        {unitOfWork.Cities.GetAll().Count}");
        Console.WriteLine($"  Address     {unitOfWork.Addresses.GetAll().Count}");
        Console.WriteLine($"  Market      {unitOfWork.Markets.GetAll().Count}");
        Console.WriteLine($"  Standard    {unitOfWork.Standards.GetAll().Count}");
        Console.WriteLine($"  Category    {unitOfWork.Categories.GetAll().Count}");
        Console.WriteLine($"  Certificate {unitOfWork.Certificates.GetAll().Count}");
        Console.WriteLine($"  Producer    {unitOfWork.Producers.GetAll().Count}");
        Console.WriteLine($"  Supplier    {unitOfWork.Suppliers.GetAll().Count}");
        Console.WriteLine($"  Service     {unitOfWork.Services.GetAll().Count}");
        Console.WriteLine($"  Label       {unitOfWork.Labels.GetAll().Count}");
        Console.WriteLine($"  Discount    {unitOfWork.Discounts.GetAll().Count}");
        Console.WriteLine($"  Ordering    {unitOfWork.Orderings.GetAll().Count}");
        Console.WriteLine($"  Product     {unitOfWork.Products.GetAll().Count}");
        Console.WriteLine($"  Delivery    {unitOfWork.Deliveries.GetAll().Count}");
        Console.WriteLine($"  Warranty    {unitOfWork.Warranties.GetAll().Count}");
    }

    private static Dictionary<string, Country> AddCountries(IUnitOfWork unitOfWork)
    {
        // Collection expression ([...]) у C# 12 для компактної ініціалізації масиву.
        // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions
        string[] names =
        [
            "Франція", "Німеччина", "Швейцарія", "США", "Японія",
            "Данія", "Швеція", "Ірландія", "Фінляндія", "Китай"
        ];

        // Словник використовується як швидкий індекс O(1) для зв'язування
        // залежних сутностей під час посіву.
        // https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2
        var map = new Dictionary<string, Country>();
        foreach (var name in names)
        {
            var country = new Country { Name = name };
            unitOfWork.Countries.Add(country);
            map[name] = country;
        }

        return map;
    }

    private static Dictionary<string, Region> AddRegions(
        IUnitOfWork unitOfWork, Dictionary<string, Country> countries)
    {
        // Масив іменованих кортежів (ValueTuple) дозволяє описувати
        // табличні дані без створення допоміжних DTO.
        // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples
        (string Key, string Name, string Country)[] rows =
        [
            ("IDF", "Іль-де-Франс", "Франція"),
            ("BY", "Баварія", "Німеччина"),
            ("NRW", "Північний Рейн-Вестфалія", "Німеччина"),
            ("ZH", "Цюрих", "Швейцарія"),
            ("AG", "Ааргау", "Швейцарія"),
            ("WI", "Вісконсин", "США"),
            ("WA", "Вашингтон", "США"),
            ("TYO", "Токіо", "Японія"),
            ("FKO", "Фукуока", "Японія"),
            ("SD", "Південна Данія", "Данія"),
            ("VL", "Вестманланд", "Швеція"),
            ("LEI", "Ленстер", "Ірландія"),
            ("UU", "Уусімаа", "Фінляндія"),
            ("GD", "Гуандун", "Китай"),
            ("LIM", "Нова Аквітанія", "Франція")
        ];

        var map = new Dictionary<string, Region>();
        // Деконструкція кортежу безпосередньо в циклі foreach.
        // https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/deconstruct
        foreach (var (key, name, country) in rows)
        {
            var region = new Region
            {
                Name = name,
                IdCountryNavigation = countries[country]
            };
            unitOfWork.Regions.Add(region);
            map[key] = region;
        }

        return map;
    }

    private static Dictionary<string, City> AddCities(
        IUnitOfWork unitOfWork, Dictionary<string, Region> regions)
    {
        (string Key, string Name, string Region)[] rows =
        [
            ("Rueil", "Рюей-Мальмезон", "IDF"),
            ("Limoges", "Лімож", "LIM"),
            ("Amberg", "Амберг", "BY"),
            ("Augsburg", "Аугсбург", "BY"),
            ("Blomberg", "Бломберг", "NRW"),
            ("Zurich", "Цюрих", "ZH"),
            ("Baden", "Баден", "AG"),
            ("Milwaukee", "Мілвокі", "WI"),
            ("Pullman", "Пулмен", "WA"),
            ("Tokyo", "Токіо", "TYO"),
            ("Kitakyushu", "Кітакюсю", "FKO"),
            ("Nordborg", "Нордборг", "SD"),
            ("Vasteras", "Вестерос", "VL"),
            ("Dublin", "Дублін", "LEI"),
            ("Helsinki", "Гельсінкі", "UU"),
            ("Shenzhen", "Шеньчжень", "GD")
        ];

        var map = new Dictionary<string, City>();
        foreach (var (key, name, region) in rows)
        {
            var city = new City
            {
                Name = name,
                IdRegionNavigation = regions[region]
            };
            unitOfWork.Cities.Add(city);
            map[key] = city;
        }

        return map;
    }

    private static Dictionary<string, Address> AddAddresses(
        IUnitOfWork unitOfWork, Dictionary<string, City> cities)
    {
        (string Key, string Street, string City)[] rows =
        [
            ("SE-HQ", "35 Rue Joseph Monier", "Rueil"),
            ("LEGRAND", "128 Av. du Marechal de Lattre", "Limoges"),
            ("SIEMENS", "Werner-von-Siemens-Str. 48", "Amberg"),
            ("KUKA", "Zugspitzstrasse 140", "Augsburg"),
            ("PHOENIX", "Flachsmarktstrasse 8", "Blomberg"),
            ("ABB-ZH", "Affolternstrasse 44", "Zurich"),
            ("ABB-BD", "Bruggerstrasse 72", "Baden"),
            ("ROCKWELL", "1201 S 2nd St", "Milwaukee"),
            ("SEL", "2350 NE Hopkins Ct", "Pullman"),
            ("ME", "2-7-3 Marunouchi", "Tokyo"),
            ("YASKAWA", "2-1 Kurosakishiroishi", "Kitakyushu"),
            ("DANFOSS", "Nordborgvej 81", "Nordborg"),
            ("HITACHI", "Kopparbergsvagen 2", "Vasteras"),
            ("EATON", "30 Pembroke Rd", "Dublin"),
            ("BECKHOFF", "Mesikuja 1", "Helsinki"),
            ("FANUC-CN", "Hi-tech Industrial Park", "Shenzhen")
        ];

        var map = new Dictionary<string, Address>();
        foreach (var (key, street, city) in rows)
        {
            var address = new Address
            {
                Street = street,
                IdCityNavigation = cities[city]
            };
            unitOfWork.Addresses.Add(address);
            map[key] = address;
        }

        return map;
    }

    private static List<Market> AddMarkets(IUnitOfWork unitOfWork, Dictionary<string, Country> countries)
    {
        (string Name, string Description, string[] CountryNames)[] rows =
        [
            ("Промисловий B2B", "OEM, шафобудування, інтегратори", ["Німеччина", "Франція", "США", "Японія"]),
            ("Дистрибуція", "Оптові склади електротехніки", ["Німеччина", "Франція", "Ірландія", "Китай"]),
            ("Енергетика", "Мережі, підстанції, генерація", ["Швейцарія", "Швеція", "США", "Німеччина"]),
            ("Машинобудування", "Верстати, лінії, OEM-привод", ["Німеччина", "Японія", "Данія", "Фінляндія"]),
            ("Роботизовані комірки", "Зварювання, палетизація, збирання", ["Німеччина", "Японія", "Китай"]),
            ("Будівлі", "Низьковольтні щити будівель", ["Франція", "Ірландія", "США"])
        ];

        // Заповнення проміжної таблиці many-to-many через навігаційну колекцію market.Countries.
        // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many
        var list = new List<Market>();
        foreach (var (name, description, countryNames) in rows)
        {
            var market = new Market { Name = name, Description = description };
            foreach (var countryName in countryNames)
                market.Countries.Add(countries[countryName]);

            unitOfWork.Markets.Add(market);
            list.Add(market);
        }

        return list;
    }

    private static Dictionary<string, Standard> AddStandards(IUnitOfWork unitOfWork)
    {
        (string Code, string Name)[] rows =
        [
            ("IEC 60947-2", "Низьковольтні вимикачі"),
            ("IEC 60947-4-1", "Контактори та пускачі"),
            ("IEC 61800-5-1", "Електроприводи: безпека"),
            ("IEC 60255", "Вимірювальні реле"),
            ("IEC 62271-100", "Високовольтні вимикачі змінного струму"),
            ("IEC 61439-1", "Низьковольтні комплектні пристрої"),
            ("ISO 10218-1", "Промислові роботи. Безпека"),
            ("IEC 61131-3", "Мови програмування ПЛК"),
            ("IEC 61508", "Функційна безпека E/E/PE"),
            ("IEC 61850", "Комунікації на підстанції")
        ];

        var map = new Dictionary<string, Standard>();
        foreach (var (code, name) in rows)
        {
            var standard = new Standard { Code = code, Name = name };
            unitOfWork.Standards.Add(standard);
            map[code] = standard;
        }

        return map;
    }

    private static Dictionary<string, Category> AddCategories(
        IUnitOfWork unitOfWork, Dictionary<string, Standard> standards)
    {
        (string Name, string[] Codes)[] rows =
        [
            ("Автоматичні вимикачі", ["IEC 60947-2", "IEC 61439-1"]),
            ("Контактори", ["IEC 60947-4-1"]),
            ("Частотні перетворювачі", ["IEC 61800-5-1"]),
            ("Сервоприводи", ["IEC 61800-5-1", "IEC 61508"]),
            ("Релейний захист", ["IEC 60255", "IEC 61850"]),
            ("ВВ апаратура", ["IEC 62271-100"]),
            ("Промислові роботи", ["ISO 10218-1"]),
            ("ПЛК", ["IEC 61131-3", "IEC 61508"]),
            ("Джерела живлення", ["IEC 61439-1"]),
            ("Датчики", ["IEC 61131-3"])
        ];

        var map = new Dictionary<string, Category>();
        foreach (var (name, codes) in rows)
        {
            var category = new Category { Name = name };
            foreach (var code in codes)
                category.Standards.Add(standards[code]);

            unitOfWork.Categories.Add(category);
            map[name] = category;
        }

        return map;
    }

    private static Dictionary<string, Certificate> AddCertificates(IUnitOfWork unitOfWork)
    {
        (string Key, string Name, string IssuedBy, DateOnly Until)[] rows =
        [
            ("ISO9001", "ISO 9001:2015", "TUV SUD", new DateOnly(2028, 6, 30)),
            ("ISO14001", "ISO 14001:2015", "DNV", new DateOnly(2027, 12, 31)),
            ("CE", "CE EU Declaration", "Internal NB", new DateOnly(2029, 1, 1)),
            ("UL", "UL 508A", "UL LLC", new DateOnly(2027, 9, 15)),
            ("IEC61850", "IEC 61850 Conformance", "UCAIug", new DateOnly(2028, 3, 1)),
            ("SIL", "IEC 61508 SIL 3", "TUV Rheinland", new DateOnly(2028, 11, 20)),
            ("ISO10218", "ISO 10218 assessment", "TUV SUD", new DateOnly(2027, 5, 1)),
            ("ROHS", "RoHS 2011/65/EU", "SGS", new DateOnly(2029, 7, 1))
        ];

        var map = new Dictionary<string, Certificate>();
        foreach (var (key, name, issuedBy, until) in rows)
        {
            var certificate = new Certificate
            {
                Name = name,
                IssuedBy = issuedBy,
                ValidUntil = until
            };
            unitOfWork.Certificates.Add(certificate);
            map[key] = certificate;
        }

        return map;
    }

    private static Dictionary<string, Producer> AddProducers(
        IUnitOfWork unitOfWork,
        Dictionary<string, Certificate> certificates,
        Dictionary<string, Address> addresses)
    {
        (string Name, string[] Certs, string[] AddressKeys)[] rows =
        [
            ("Schneider Electric", ["ISO9001", "CE", "ROHS"], ["SE-HQ"]),
            ("Legrand", ["ISO9001", "CE"], ["LEGRAND"]),
            ("Siemens", ["ISO9001", "SIL", "CE", "UL"], ["SIEMENS"]),
            ("KUKA", ["ISO9001", "ISO10218", "CE"], ["KUKA"]),
            ("Phoenix Contact", ["ISO9001", "CE", "ROHS"], ["PHOENIX"]),
            ("ABB", ["ISO9001", "IEC61850", "SIL", "CE"], ["ABB-ZH", "ABB-BD"]),
            ("Rockwell Automation", ["ISO9001", "UL", "SIL"], ["ROCKWELL"]),
            ("SEL", ["ISO9001", "IEC61850", "UL"], ["SEL"]),
            ("Mitsubishi Electric", ["ISO9001", "CE", "UL"], ["ME"]),
            ("Yaskawa", ["ISO9001", "ISO10218", "CE"], ["YASKAWA"]),
            ("Danfoss", ["ISO9001", "CE", "ROHS"], ["DANFOSS"]),
            ("Hitachi Energy", ["ISO9001", "IEC61850", "ISO14001"], ["HITACHI"]),
            ("Eaton", ["ISO9001", "UL", "CE"], ["EATON"]),
            ("Beckhoff", ["ISO9001", "CE", "SIL"], ["BECKHOFF"]),
            ("FANUC", ["ISO9001", "ISO10218", "CE"], ["FANUC-CN"])
        ];

        var map = new Dictionary<string, Producer>();
        foreach (var (name, certs, addressKeys) in rows)
        {
            var producer = new Producer { Name = name };
            foreach (var cert in certs)
                producer.Certificates.Add(certificates[cert]);
            foreach (var key in addressKeys)
                producer.Addresses.Add(addresses[key]);

            unitOfWork.Producers.Add(producer);
            map[name] = producer;
        }

        return map;
    }

    private static Dictionary<string, Service> AddServices(IUnitOfWork unitOfWork)
    {
        (string Key, string Name, string Description)[] rows =
        [
            ("STOCK", "Складська наявність", "Відвантаження зі складу дистриб'ютора"),
            ("PANEL", "Збирання щитів", "Комплектація та збирання НКУ"),
            ("DRIVE", "Пусконалагодження приводу", "Параметризація ПЧ і серво"),
            ("RELAY", "Налагодження РЗА", "Уставки, IEC 61850, випробування"),
            ("ROBOT", "Інтеграція робота", "Комірка, захват, безпека"),
            ("TRAIN", "Навчання персоналу", "Курси з апаратури виробника")
        ];

        var map = new Dictionary<string, Service>();
        foreach (var (key, name, description) in rows)
        {
            var service = new Service { Name = name, Description = description };
            unitOfWork.Services.Add(service);
            map[key] = service;
        }

        return map;
    }

    private static Dictionary<string, Supplier> AddSuppliers(
        IUnitOfWork unitOfWork,
        Dictionary<string, Service> services,
        Dictionary<string, Address> addresses)
    {
        (string Name, string[] ServiceKeys, string AddressKey)[] rows =
        [
            ("Sonepar", ["STOCK", "PANEL"], "SE-HQ"),
            ("Rexel", ["STOCK", "PANEL", "TRAIN"], "LEGRAND"),
            ("RS Components", ["STOCK", "TRAIN"], "PHOENIX"),
            ("DigiKey", ["STOCK"], "MIL-PLACEHOLDER"),
            ("Mouser Electronics", ["STOCK"], "MIL-PLACEHOLDER"),
            ("Galco", ["STOCK", "DRIVE"], "ROCKWELL"),
            ("Automation24", ["STOCK", "DRIVE", "TRAIN"], "SIEMENS"),
            ("Farnell", ["STOCK"], "EATON")
        ];

        var map = new Dictionary<string, Supplier>();
        foreach (var (name, serviceKeys, addressKey) in rows)
        {
            var supplier = new Supplier { Name = name };
            foreach (var key in serviceKeys)
                supplier.Services.Add(services[key]);

            var resolvedAddress = addressKey == "MIL-PLACEHOLDER" ? 
                "ROCKWELL" : addressKey;
            supplier.Addresses.Add(addresses[resolvedAddress]);

            unitOfWork.Suppliers.Add(supplier);
            map[name] = supplier;
        }

        return map;
    }

    private static Dictionary<string, Label> AddLabels(IUnitOfWork unitOfWork)
    {
        (string Name, string Color)[] rows =
        [
            ("Низьковольтне", "#1F6FEB"),
            ("Високовольтне", "#D1242F"),
            ("Релейний захист", "#E6B325"),
            ("Електропривод", "#3DFF7A"),
            ("Робототехніка", "#A371F7"),
            ("Новинка", "#2DA44E"),
            ("Склад", "#8B949E"),
            ("SIL", "#F0883E")
        ];

        var map = new Dictionary<string, Label>();
        foreach (var (name, color) in rows)
        {
            var label = new Label { Name = name, ColorHex = color };
            unitOfWork.Labels.Add(label);
            map[name] = label;
        }

        return map;
    }

    private static Dictionary<string, Discount> AddDiscounts(IUnitOfWork unitOfWork)
    {
        (string Key, string Name, float Percent)[] rows =
        [
            ("OEM5", "OEM 5%", 5f),
            ("PROJ8", "Проєкт 8%", 8f),
            ("VOL12", "Обсяг 12%", 12f),
            ("NONE0", "Без знижки", 0f)
        ];

        var map = new Dictionary<string, Discount>();
        foreach (var (key, name, percent) in rows)
        {
            var discount = new Discount { Name = name, DiscountPercent = percent };
            unitOfWork.Discounts.Add(discount);
            map[key] = discount;
        }

        return map;
    }

    private static Dictionary<string, Ordering> AddOrderings(IUnitOfWork unitOfWork)
    {
        (string Key, string Code, decimal Price, string Unit, short Min)[] rows =
        [
            ("PCS", "PCS-1", 0m, "шт.", 1),
            ("BOX10", "BOX-10", 0m, "кор. 10", 10),
            ("BOX5", "BOX-5", 0m, "кор. 5", 5),
            ("PAL", "PALLET", 0m, "палета", 1),
            ("CELL", "ROBOT-CELL", 0m, "комірка", 1)
        ];

        var map = new Dictionary<string, Ordering>();
        foreach (var (key, code, price, unit, min) in rows)
        {
            var ordering = new Ordering
            {
                OrderCode = code,
                PriceEur = price,
                PackingUnit = unit,
                MinOrderQuantity = min
            };
            unitOfWork.Orderings.Add(ordering);
            map[key] = ordering;
        }

        return map;
    }

    private static Dictionary<string, Product> AddProducts(
        IUnitOfWork unitOfWork,
        Dictionary<string, Category> categories,
        Dictionary<string, Producer> producers,
        Dictionary<string, Label> labels,
        Dictionary<string, Discount> discounts,
        Dictionary<string, Ordering> orderings)
    {
        (string Key, string Type, string Category, string Producer, decimal Price, int Qty,
            string Discount, string Ordering, string[] Tags)[] rows =
        [
            ("IC60", "Acti9 iC60N 16A 1P+N", "Автоматичні вимикачі", "Schneider Electric", 28.50m, 240, "OEM5", "BOX10", ["Низьковольтне", "Склад"]),
            ("S202", "S202-C16 2P", "Автоматичні вимикачі", "ABB", 31.20m, 180, "OEM5", "BOX10", ["Низьковольтне", "Склад"]),
            ("QO120", "QO120 20A 1P", "Автоматичні вимикачі", "Schneider Electric", 18.90m, 320, "VOL12", "BOX10", ["Низьковольтне"]),
            ("FAZ", "FAZ-C16/1", "Автоматичні вимикачі", "Eaton", 22.40m, 150, "PROJ8", "BOX10", ["Низьковольтне", "Склад"]),
            ("LC1D", "TeSys D LC1D09M7", "Контактори", "Schneider Electric", 46.00m, 90, "OEM5", "BOX5", ["Низьковольтне", "Склад"]),
            ("3RT2", "3RT2026-1BB40", "Контактори", "Siemens", 78.50m, 60, "PROJ8", "PCS", ["Низьковольтне"]),
            ("AF09", "AF09-30-10-13", "Контактори", "ABB", 52.10m, 70, "OEM5", "BOX5", ["Низьковольтне"]),
            ("G120", "SINAMICS G120 1.5kW", "Частотні перетворювачі", "Siemens", 410.00m, 24, "PROJ8", "PCS", ["Електропривод", "Новинка"]),
            ("ACS580", "ACS580-01-09A4-4", "Частотні перетворювачі", "ABB", 690.00m, 16, "PROJ8", "PCS", ["Електропривод"]),
            ("FC51", "VLT FC 51 1.5kW", "Частотні перетворювачі", "Danfoss", 365.00m, 20, "OEM5", "PCS", ["Електропривод", "Склад"]),
            ("GA500", "GA500 4.0kW", "Частотні перетворювачі", "Yaskawa", 540.00m, 12, "PROJ8", "PCS", ["Електропривод"]),
            ("V90", "SINAMICS V90 0.4kW", "Сервоприводи", "Siemens", 480.00m, 18, "PROJ8", "PCS", ["Електропривод", "SIL"]),
            ("KINETIX", "Kinetix 5500 2198", "Сервоприводи", "Rockwell Automation", 1250.00m, 8, "NONE0", "PCS", ["Електропривод", "Новинка"]),
            ("MRJ4", "MR-J4-10B", "Сервоприводи", "Mitsubishi Electric", 620.00m, 14, "OEM5", "PCS", ["Електропривод"]),
            ("REL670", "REL670 2.2.1", "Релейний захист", "ABB", 8900.00m, 4, "PROJ8", "PCS", ["Релейний захист", "Високовольтне"]),
            ("SEL751", "SEL-751 Feeder", "Релейний захист", "SEL", 4200.00m, 6, "NONE0", "PCS", ["Релейний захист"]),
            ("7SJ82", "SIPROTEC 7SJ82", "Релейний захист", "Siemens", 5100.00m, 5, "PROJ8", "PCS", ["Релейний захист", "SIL"]),
            ("REF615", "REF615 Feeder", "Релейний захист", "ABB", 3100.00m, 7, "OEM5", "PCS", ["Релейний захист"]),
            ("VD4", "VD4 12kV 1250A", "ВВ апаратура", "ABB", 6400.00m, 3, "PROJ8", "PAL", ["Високовольтне"]),
            ("3AH", "3AH4 12kV", "ВВ апаратура", "Siemens", 7100.00m, 2, "NONE0", "PAL", ["Високовольтне"]),
            ("ZX2", "ZX2 36kV GIS", "ВВ апаратура", "ABB", 48000.00m, 1, "PROJ8", "PAL", ["Високовольтне", "Новинка"]),
            ("KR10", "KR 10 R1100", "Промислові роботи", "KUKA", 28500.00m, 2, "PROJ8", "CELL", ["Робототехніка"]),
            ("LRMATE", "LR Mate 200iD", "Промислові роботи", "FANUC", 24000.00m, 2, "NONE0", "CELL", ["Робототехніка", "Новинка"]),
            ("GP8", "GP8", "Промислові роботи", "Yaskawa", 22000.00m, 2, "PROJ8", "CELL", ["Робототехніка"]),
            ("RV7", "RV-7FRL", "Промислові роботи", "Mitsubishi Electric", 19800.00m, 1, "OEM5", "CELL", ["Робототехніка"]),
            ("S7-1500", "CPU 1516-3 PN/DP", "ПЛК", "Siemens", 2450.00m, 15, "PROJ8", "PCS", ["Низьковольтне", "SIL"]),
            ("CX5130", "CX5130", "ПЛК", "Beckhoff", 1680.00m, 11, "OEM5", "PCS", ["Низьковольтне", "Новинка"]),
            ("L306", "CompactLogix 5380", "ПЛК", "Rockwell Automation", 2890.00m, 9, "NONE0", "PCS", ["Низьковольтне"]),
            ("QUINT", "QUINT4-PS/1AC/24DC/10", "Джерела живлення", "Phoenix Contact", 215.00m, 80, "VOL12", "BOX5", ["Низьковольтне", "Склад"]),
            ("SITOP", "SITOP PSU6200 24V/10A", "Джерела живлення", "Siemens", 189.00m, 70, "OEM5", "BOX5", ["Низьковольтне", "Склад"])
        ];

        var map = new Dictionary<string, Product>();
        foreach (var (key, type, category, producer, price, qty, discount, ordering, tags) in rows)
        {
            var product = new Product
            {
                ProductType = type,
                PriceEur = price,
                Quantity = qty,
                IdCategoryNavigation = categories[category],
                IdProducerNavigation = producers[producer],
                IdDiscountNavigation = discounts[discount],
                IdOrderingNavigation = orderings[ordering]
            };

            foreach (var tag in tags)
                product.Labels.Add(labels[tag]);

            unitOfWork.Products.Add(product);
            map[key] = product;
        }

        var sensor = new Product
        {
            ProductType = "PT-100 інтерфейс",
            PriceEur = 64.00m,
            Quantity = 140,
            IdCategoryNavigation = categories["Датчики"],
            IdProducerNavigation = producers["Phoenix Contact"],
            IdDiscountNavigation = discounts["VOL12"],
            IdOrderingNavigation = orderings["BOX10"]
        };
        sensor.Labels.Add(labels["Низьковольтне"]);
        sensor.Labels.Add(labels["Склад"]);
        unitOfWork.Products.Add(sensor);
        map["PT100"] = sensor;

        return map;
    }

    private static void AddDeliveries(
        IUnitOfWork unitOfWork,
        Dictionary<string, Product> products,
        Dictionary<string, Supplier> suppliers)
    {
        (string Product, string Supplier, decimal Price, int Qty, DateOnly Date)[] rows =
        [
            ("IC60", "Sonepar", 21.40m, 200, new DateOnly(2026, 11, 12)),
            ("LC1D", "Sonepar", 34.80m, 80, new DateOnly(2026, 11, 18)),
            ("S202", "Rexel", 24.10m, 120, new DateOnly(2026, 10, 3)),
            ("G120", "Automation24", 355.00m, 10, new DateOnly(2026, 9, 22)),
            ("ACS580", "Rexel", 610.00m, 6, new DateOnly(2026, 12, 1)),
            ("FC51", "RS Components", 298.00m, 15, new DateOnly(2026, 8, 14)),
            ("SEL751", "Galco", 3900.00m, 3, new DateOnly(2026, 7, 30)),
            ("REL670", "Rexel", 8200.00m, 2, new DateOnly(2026, 6, 19)),
            ("VD4", "Sonepar", 5900.00m, 1, new DateOnly(2026, 5, 8)),
            ("KR10", "Automation24", 27000.00m, 1, new DateOnly(2026, 4, 2)),
            ("S7-1500", "Automation24", 2210.00m, 8, new DateOnly(2026, 11, 2)),
            ("QUINT", "RS Components", 168.00m, 40, new DateOnly(2026, 12, 9)),
            ("KINETIX", "DigiKey", 1190.00m, 4, new DateOnly(2026, 10, 27)),
            ("LRMATE", "Mouser Electronics", 22800.00m, 1, new DateOnly(2026, 3, 16)),
            ("REF615", "Farnell", 2890.00m, 3, new DateOnly(2026, 9, 5))
        ];

        foreach (var (product, supplier, price, qty, date) in rows)
        {
            unitOfWork.Deliveries.Add(new Delivery
            {
                PriceEur = price,
                Quantity = qty,
                DateOfDelivery = date,
                IdProductNavigation = products[product],
                IdSupplierNavigation = suppliers[supplier]
            });
        }
    }

    private static void AddWarranties(IUnitOfWork unitOfWork, Dictionary<string, Product> products)
    {
        (string Product, decimal Price, int Qty, DateOnly Until)[] rows =
        [
            ("IC60", 0m, 240, new DateOnly(2028, 11, 12)),
            ("G120", 45m, 24, new DateOnly(2028, 9, 22)),
            ("ACS580", 60m, 16, new DateOnly(2029, 12, 1)),
            ("V90", 70m, 18, new DateOnly(2028, 1, 15)),
            ("SEL751", 0m, 6, new DateOnly(2036, 7, 30)),
            ("REL670", 0m, 4, new DateOnly(2031, 6, 19)),
            ("VD4", 180m, 3, new DateOnly(2031, 5, 8)),
            ("KR10", 900m, 2, new DateOnly(2028, 4, 2)),
            ("LRMATE", 800m, 2, new DateOnly(2028, 3, 16)),
            ("S7-1500", 0m, 15, new DateOnly(2029, 11, 2)),
            ("CX5130", 40m, 11, new DateOnly(2029, 2, 1)),
            ("QUINT", 0m, 80, new DateOnly(2031, 12, 9))
        ];

        foreach (var (product, price, qty, until) in rows)
        {
            unitOfWork.Warranties.Add(new Warranty
            {
                PriceEur = price,
                Quantity = qty,
                WarrantyEndDate = until,
                IdProductNavigation = products[product]
            });
        }
    }
}
