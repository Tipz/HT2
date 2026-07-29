# Шаг 1. Анализ проекта Home Services Dashboard

## Краткое описание

**Home Services Dashboard** — веб-приложение, которое служит стартовой страницей домашней сети. Оно показывает карточки доступных сервисов, позволяет фильтровать их по категориям и предоставляет интерфейс управления каталогом.

Основные возможности MVP:

- просмотр активных домашних сервисов;
- фильтрация сервисов по категориям;
- создание, редактирование и удаление сервисов;
- включение и отключение карточек;
- управление категориями;
- безопасный переход только по абсолютным `http`- и `https`-ссылкам;
- адаптивная работа на настольных и мобильных устройствах.

Аутентификация и авторизация в текущий MVP не входят, поэтому приложение рассчитано на размещение в доверенной домашней сети или за защищённым reverse proxy/firewall.

## Технологический стек

| Область | Технологии |
| --- | --- |
| Язык и платформа | C#, .NET 10 (`net10.0`, SDK `10.0.302`) |
| Web и UI | ASP.NET Core Blazor Web App, Interactive Server, MudBlazor 9.7.0 |
| Доступ к данным | Entity Framework Core 10.0.10 |
| База данных | SQLite; архитектура допускает последующий переход на PostgreSQL |
| Валидация | FluentValidation 12.1.1 |
| Логирование | `Microsoft.Extensions.Logging`, Serilog.AspNetCore 10.0.0 |
| Тестирование | xUnit 2.9.3, стандартные `Assert`, bUnit 2.8.6, SQLite integration tests |
| Контейнеризация | Docker, Docker Compose, постоянный volume для файла SQLite |
| Качество кода | Nullable reference types, implicit usings, .NET analyzers, warnings as errors, `.editorconfig` |

Версии NuGet-пакетов управляются централизованно через `Directory.Packages.props`, а версия SDK закреплена в `global.json`.

## Архитектура

Проект использует упрощённую Clean Architecture и Vertical Slice Architecture. Solution разделён на четыре проекта:

```text
src/
  HomeServicesDashboard.Domain/         # сущности и бизнес-правила
  HomeServicesDashboard.Application/    # use cases, DTO, validators и контракты
  HomeServicesDashboard.Infrastructure/ # EF Core, SQLite, migrations, реализации хранилищ
  HomeServicesDashboard.Web/            # Blazor UI, маршрутизация и DI composition root
tests/
  HomeServicesDashboard.UnitTests/
  HomeServicesDashboard.IntegrationTests/
  HomeServicesDashboard.ComponentTests/
```

Направление зависимостей: `Domain <- Application <- Infrastructure/Web`. Domain не зависит от UI и инфраструктуры; Blazor-компоненты не обращаются к `DbContext` напрямую. Прикладной код сгруппирован по пользовательским сценариям: получение, создание, изменение, удаление и переключение активности сервисов, а также работа с категориями.

## Ключевые требования к разработке

- Соблюдать границы слоёв и не размещать бизнес-логику в Razor-компонентах.
- Проверять изменяющие команды через FluentValidation на серверной границе.
- Считать URL и текстовые поля недоверенными данными; разрешать только абсолютные URL со схемами `http` и `https`.
- Передавать `CancellationToken` по всей цепочке асинхронных операций ввода-вывода.
- Использовать nullable reference types, понятные имена и суффикс `Async` для асинхронных методов.
- Хранить даты и время в UTC; для новых полей использовать `DateTimeOffset`.
- Логировать через `ILogger<T>` и структурированные шаблоны, не раскрывая секреты и чувствительные данные.
- Описывать изменения схемы только EF Core migrations; не использовать `EnsureCreated` в production.
- Покрывать бизнес-правила unit-тестами, persistence — изолированными SQLite integration tests, критичные компоненты — bUnit-тестами.
- Не добавлять новые библиотеки, архитектурные абстракции или проекты без текущей проверяемой необходимости.
- Сохранять единый UI-подход на MudBlazor, доступность с клавиатуры и адаптивную вёрстку.
- Перед завершением изменений выполнять сборку, тесты и проверку форматирования затронутого решения.

## Основные команды проекта

```powershell
dotnet restore .\HomeServicesDashboard.slnx
dotnet build .\HomeServicesDashboard.slnx --no-restore
dotnet test .\HomeServicesDashboard.slnx --no-build
dotnet format .\HomeServicesDashboard.slnx --verify-no-changes --no-restore
dotnet run --project .\src\HomeServicesDashboard.Web\HomeServicesDashboard.Web.csproj
```

При локальном запуске приложение использует SQLite-файл `src/HomeServicesDashboard.Web/data/home-services.db`. В Docker Compose оно доступно на порту `8080`, а база хранится в volume `dashboard-data` по пути `/app/data/home-services.db`.
