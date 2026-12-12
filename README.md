# Учет работников (EmployeeAccounting)

Desktop-приложение для HR-отдела, предназначенное для ведения учёта сотрудников организации, их должностей, подразделений, контактных данных и фотографий.

> **Статус проекта:** в активной разработке (ветка `develop`).  
> На текущем этапе реализованы сущности `Domain`, DTO, валидация и бизнес-сервис в `Application`, автоинициализация PostgreSQL, загрузка справочников из CSV и репозитории на `Npgsql` в `Infrastructure`, а также DI-контейнер в `WinForms`.

---

## Архитектура проекта

Проект построен по принципам **Clean Architecture** и **SOLID** с чётким разделением ответственности между слоями:

```text
EmployeeAccounting/
└── src/
    ├── EmployeeAccounting.Domain          # Сущности предметной области (Employee, Department, Position, Locality)
    ├── EmployeeAccounting.Application     # Бизнес-логика (EmployeeService), DTO, интерфейсы, валидация
    ├── EmployeeAccounting.Infrastructure  # Доступ к данным (PostgreSQL / Npgsql, DatabaseInitializer, репозитории, CSV-справочники)
    └── EmployeeAccounting.WinForms        # Пользовательский интерфейс (Windows Forms, .NET 10, DI)
```

### Зависимости слоёв
- **`Domain`** — не зависит ни от одного проекта.
- **`Application`** — зависит только от `Domain`; определяет интерфейсы (`IEmployeeRepository`, `ILookupRepository`, `IEmployeeService`, `IDatabaseInitializer`, `IEmployeeValidator`).
- **`Infrastructure`** — зависит от `Application` и `Domain`; реализует работу с PostgreSQL через `Npgsql`.
- **`WinForms`** — внешний слой представления (UI) и точка сборки зависимостей (`Program.cs`).

---

## Что реализовано на данный момент

- **Предметная область (`Domain`):**
  - `Employee` — карточка сотрудника (ФИО, дата рождения, место рождения, телефон, email, адрес, должность, подразделение, зарплата, примечание, фото `byte[]?`, метод `GetFullName()`).
  - `Department`, `Position`, `Locality` — справочники.
- **Слой приложения (`Application`):**
  - **DTO и фильтры:** `EmployeeListItemDto`, `EmployeeDetailsDto`, `EmployeeSearchFilter` (с поддержкой поиска по ФИО, подразделению и диапазону дат рождения), `LookupItemDto`.
  - **Валидация:** `EmployeeValidator` (`IEmployeeValidator`), `ValidationResult`, `ValidationError`, `ValidationException` — проверка обязательных полей, длин строк под схему БД, форматов телефона/email, неотрицательной зарплаты и ограничения размера фото до 10 МБ.
  - **Сервис:** `EmployeeService` (`IEmployeeService`) — координация валидации, маппинга и вызовов репозитория.
- **Инфраструктура (`Infrastructure`):**
  - **Инициализация БД:** `DatabaseInitializer` автоматически создаёт базу `employee_accounting`, таблицы (`localities`, `departments`, `positions`, `employees` с внешними ключами, индексами и `BYTEA` для фото) и идемпотентно наполняет справочники из CSV-файлов (`Data/departments.csv`, `Data/positions.csv`, `Data/localities.csv`).
  - **Репозитории (`Npgsql`):** `LookupRepository` и `EmployeeRepository` с параметризованными SQL-запросами (защита от SQL-инъекций).
- **Интерфейс (`WinForms`):**
  - Настроен DI-контейнер (`Microsoft.Extensions.DependencyInjection`), чтение `appsettings.json` и инициализация БД при старте в `Program.cs`.
  - Базовый каркас форм `EmployeeListForm` и `EmployeeDetailsForm` с внедрением зависимостей через конструктор.

---

## Стек технологий

- **Язык и платформа:** C#, .NET 10
- **UI:** Windows Forms (Windows 11)
- **БД и доступ к данным:** PostgreSQL, Npgsql, Microsoft.Extensions.Configuration.Json, Microsoft.Extensions.DependencyInjection
- **Этап II (в плане):** ASP.NET Core Web API, Entity Framework Core, Swagger, HTTPS + Token Auth, Aspose.Words (генерация DOCX), Docker / Docker Compose

---

## Подготовка и запуск

### Требования
- [.NET 10 SDK](https://dotnet.microsoft.com/) / Visual Studio с поддержкой Windows Forms
- PostgreSQL (локально или на виртуальной машине Ubuntu LTS)
- Windows 10 / 11

### Настройка подключения к БД
1. Скопируйте `src/EmployeeAccounting.WinForms/appsettings.Example.json` в `src/EmployeeAccounting.WinForms/appsettings.json` (файл `appsettings.json` исключён из Git через `.gitignore`).
2. Укажите параметры вашего сервера PostgreSQL в `ConnectionStrings:DefaultConnection`.
3. При первом запуске приложение само создаст БД `employee_accounting`, таблицы и заполнит справочники из CSV-файлов.

### Запуск
- **В Visual Studio:** откройте `EmployeeAccounting.slnx`, назначьте `EmployeeAccounting.WinForms` запускаемым проектом и нажмите **F5**.
- **Через терминал:**
  ```powershell
  dotnet run --project src/EmployeeAccounting.WinForms/EmployeeAccounting.WinForms.csproj
  ```

---

## Дорожная карта

- **Этап I (Desktop + PostgreSQL):**
  - [x] Каркас решения и сущности `Domain`
  - [x] DTO, интерфейсы и валидация в `Application`
  - [x] Схема БД PostgreSQL и начальная загрузка справочников из CSV
  - [x] Репозитории (`Npgsql`) и сервисный слой (`EmployeeService`, DI)
  - [ ] Полный UI форм списка и карточки сотрудника (поиск, фото, валидация)
  - [ ] Развёртывание PostgreSQL на Ubuntu LTS (VMware)
- **Этап II (Web API + Docker + DOCX):**
  - [ ] Сервер на ASP.NET Core Web API + Swagger + EF Core
  - [ ] HTTPS (самоподписанный сертификат) и аутентификация по токену
  - [ ] Генерация `.docx` по шаблону через `Aspose.Words` (ветка `feature_1`)
  - [ ] Перевод WinForms-клиента на REST API
  - [ ] Контейнеризация сервера и БД в `docker compose`
