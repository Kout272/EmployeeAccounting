# Учет работников (EmployeeAccounting)

Desktop-приложение для HR-отдела, предназначенное для ведения учёта сотрудников организации, их должностей, подразделений, контактных данных и фотографий.

> **Статус проекта:** в активной разработке (ветка `develop`).  
> На текущем этапе заложена архитектура решения, модели предметной области, DTO, интерфейсы слоёв и валидация входных данных.

---

## Архитектура проекта

Проект построен по принципам **Clean Architecture** и **SOLID** с чётким разделением ответственности между слоями:

```text
EmployeeAccounting/
└── src/
    ├── EmployeeAccounting.Domain          # Сущности предметной области (Employee, Department, Position, Locality)
    ├── EmployeeAccounting.Application     # Бизнес-логика, DTO, интерфейсы репозиториев/сервисов, валидация
    ├── EmployeeAccounting.Infrastructure  # Доступ к данным и внешним ресурсам (PostgreSQL — в разработке)
    └── EmployeeAccounting.WinForms        # Пользовательский интерфейс (Windows Forms, .NET 10)
```

## Дорожная карта

- **Этап I (Desktop + PostgreSQL):**
  - [x] Каркас решения и сущности `Domain`
  - [x] DTO, интерфейсы и валидация в `Application`
  - [x] Схема БД PostgreSQL и начальная загрузка справочников из CSV
  - [x] Репозитории (`Npgsql`) и сервисный слой
  - [ ] Полный UI форм списка и карточки сотрудника (поиск, фото, валидация)
  - [ ] Развёртывание PostgreSQL на Ubuntu LTS (VMware)
- **Этап II (Web API + Docker + DOCX):**
  - [ ] Сервер на ASP.NET Core Web API + Swagger + EF Core
  - [ ] HTTPS (самоподписанный сертификат) и аутентификация по токену
  - [ ] Генерация `.docx` по шаблону через `Aspose.Words` (ветка `feature_1`)
  - [ ] Перевод WinForms-клиента на REST API
  - [ ] Контейнеризация сервера и БД в `docker compose`
