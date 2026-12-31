# PriceTags

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![Database First](https://img.shields.io/badge/EF_Core-Database_First-512BD4)
![Code First](https://img.shields.io/badge/EF_Core-Code_First-6E40C9)
![SQL Server](https://img.shields.io/badge/SQL_Server-Local-CC2927?logo=microsoftsqlserver&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-2026-5C2D91?logo=visualstudio&logoColor=white)
![SSMS](https://img.shields.io/badge/SSMS-Management_Studio-CC2927?logo=microsoftsqlserver&logoColor=white)

Тренувальний проєкт бази даних на **.NET** / **Entity Framework Core** (поєднання підходів **Database First** та **Code First**): каталог електротехнічної продукції, зв’язки `1:N` і `M:N`, репозиторії з CRUD, патерн **Unit of Work** та логування через **ILogger**.

> **Підхід до розробки:** початкова модель сутностей та контекст були згенеровані з наявної бази даних (**Database First** / Scaffolding), а подальші зміни схеми, налаштування правил видалення та міграції ведуться за підходом **Code First**. Scaffolding виконано з початкової бази `PriceTags`, а міграції створюють нову базу `PriceTagsDb`.

---

## 📋 Вимоги та інструменти

- **IDE:** Visual Studio 2026
- **Адміністрування БД:** SQL Server Management Studio (SSMS) 2022
- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- **SQL Server** (локальний екземпляр, наприклад `WOLF\MSSQLSERVER01`)
- [EF Core tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet):

```powershell
dotnet tool install --global dotnet-ef
```

---

## ⚙️ Налаштування рядка підключення

Рядок підключення зберігається в **User Secrets** (не в репозиторії):

```powershell
dotnet user-secrets set "ConnectionStrings:PriceTagsDb" "Server=ВАШ_СЕРВЕР;Database=PriceTagsDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

> **У Visual Studio 2026:** ПКМ по проєкту → **Manage User Secrets**.

Приклад вмісту `secrets.json`:

```json
{
  "ConnectionStrings": {
    "PriceTagsDb": "Server=WOLF\\MSSQLSERVER01;Database=PriceTagsDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

---

## 🗄️ Міграції та база даних

Переглянути список міграцій та застосувати їх до БД:

```powershell
dotnet ef migrations list
dotnet ef database update
```

Перестворити базу даних з нуля:

```powershell
dotnet ef database drop --force
dotnet ef database update
```

> Для роботи `dotnet ef` без запуску всього застосунку реалізовано design-time фабрику **`PriceTagsDbContextFactory`**.

---

## 🚀 Запуск

```powershell
dotnet run
```

**Що відбувається при першому запуску на порожній БД:**
1. Посів (seeding) каталогу електротехніки — усі сутності та зв’язки `M:N`.
2. Підрахунок кількості записів у таблицях.
3. Демонстрація CRUD через репозиторії та `Unit of Work` (`Label`, `Discount`, `Service`, `Product`).
4. Демонстрація транзакції: `Delivery` + `Warranty` додаються разом через `ExecuteInTransaction`, після чого поставка оновлюється, а обидва записи видаляються (окремими викликами `Save()`).

> Якщо в таблиці `Product` уже є записи, повторний запуск пропускає посів і підрахунок записів. CRUD-демонстрація виконується при кожному запуску.

---

## 📁 Структура проєкту

```text
PriceTags/
├── Models/                 # сутності (Database First + Data Annotations), DbContext, design-time factory
├── Repositories/           # IRepository<T>, Repository<T>, репозиторії сутностей
├── UnitOfWork/             # IUnitOfWork, UnitOfWork
├── Seed/                   # ElectricalCatalogSeeder, лог запуску
├── Migrations/             # EF Core міграції (Code First)
├── Screenshots/            # скріншоти
└── Program.cs              # Generic Host, DI, User Secrets
```

---

## 🔗 Модель даних

| Тип зв’язку | Приклади сутностей |
| :--- | :--- |
| **1:N** | `Country` → `Region` → `City` → `Address`<br>`Product` → `Delivery`, `Warranty`<br>`Supplier` → `Delivery`<br>`Discount` / `Ordering` → `Product` (необов’язкові)<br>`Category` / `Producer` → `Product` |
| **M:N** | `Product` ↔ `Label`<br>`Producer` ↔ `Address` / `Certificate`<br>`Supplier` ↔ `Address` / `Service`<br>`Category` ↔ `Standard`<br>`Country` ↔ `Market` |

Правила видалення для зв'язків 1:N налаштовані у Fluent API (Restrict, Cascade, SetNull); для проміжних таблиць M:N діє стандартне каскадне видалення EF Core.

---

## 🧩 Репозиторії та Unit of Work

Для кожної сутності реалізовано окремий репозиторій зі стандартним набором методів:
- `Add(entity)`
- `GetAll()`
- `GetById(id)`
- `Update(entity)`
- `Delete(id)`

Збереження змін виконується **виключно** через `IUnitOfWork.Save()` або `ExecuteInTransaction(...)`. Усі дії репозиторіїв і виклики `SaveChanges` логуються через `ILogger`.

---

## 📚 Документація та матеріали здачі

- [Лог запуску](Seed/terminal-ef-migrate-seed-crud.log.txt): міграції, посів, CRUD, транзакція
- [Скріншоти](Screenshots/): діаграми БД, код і термінал (частина знімків показує проміжні етапи розробки)

---

## 🌐 Корисні посилання

**Database First, контекст і модель**

- [EF Core — Scaffolding (зворотний інжиніринг)](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/)
- [EF Core — Моделювання](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [EF Core — Створення DbContext під час проєктування](https://learn.microsoft.com/en-us/ef/core/cli/dbcontext-creation#from-a-design-time-factory)
- [EF Core — Рядки підключення](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-strings)
- [.NET — Аннотації даних](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations)

**Зв’язки та міграції**

- [EF Core — Один-до-багатьох](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many)
- [EF Core — Багато-до-багатьох](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many)
- [EF Core — Каскадне видалення](https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete)
- [EF Core — Міграції](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [EF Core — CLI-інструменти](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

**Робота з даними**

- [EF Core — Запити](https://learn.microsoft.com/en-us/ef/core/querying/)
- [EF Core — Збереження даних](https://learn.microsoft.com/en-us/ef/core/saving/basic)
- [EF Core — Пов’язані дані](https://learn.microsoft.com/en-us/ef/core/saving/related-data)
- [EF Core — Транзакції](https://learn.microsoft.com/en-us/ef/core/saving/transactions)

**Інфраструктура застосунку**

- [.NET — Універсальний хост](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
- [.NET — Впровадження залежностей](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
- [.NET — Час життя сервісів](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [.NET — Логування](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging)
- [ASP.NET Core — Секрети користувача](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)
