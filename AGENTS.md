# Инструкции для AI-агентов: Home Services Dashboard

## 1. Контекст проекта

Home Services Dashboard — стартовая страница домашней сети для быстрого перехода к локальным и внешним сервисам. Основные пользователи — владелец и участники домашней сети; административные операции предназначены для пользователя, который управляет каталогом сервисов.

Целевые функции:

- просмотр карточек активных сервисов;
- группировка или фильтрация по категориям;
- добавление, редактирование и удаление сервисов;
- включение и отключение карточек;
- безопасный переход по URL сервиса;
- адаптивная работа на настольных и мобильных устройствах.

Заданный стек: C# и .NET 10, ASP.NET Core Blazor Web App в режиме Interactive Server, nullable reference types и implicit usings, Entity Framework Core 10, SQLite с возможностью перехода на PostgreSQL, FluentValidation, `Microsoft.Extensions.Logging` с Serilog, xUnit, стандартные `Assert`, bUnit и Docker. Предпочтительная UI-библиотека — MudBlazor; другую зрелую open-source библиотеку можно использовать только тогда, когда она уже принята проектом. Не смешивать UI-библиотеки без обоснования.

Текущая стадия: репозиторий содержит только учебную документацию. Solution, проекты, исходный код, тесты, `.editorconfig`, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `appsettings*.json`, миграции, `Dockerfile` и Compose-файлы отсутствуют. Указанные ниже структура и команды являются целевым планом до появления соответствующих файлов, а не описанием существующей реализации.

## 2. Приоритет источников истины

При конфликте руководствоваться источниками в таком порядке:

1. требования пользователя;
2. существующее поведение и тесты;
3. локальный `AGENTS.md`, действующий для изменяемой директории;
4. корневой `AGENTS.md`;
5. документация проекта;
6. общие соглашения экосистемы .NET.

Перед изменением файла искать применимые `AGENTS.md` от корня до его директории; более локальный файл уточняет правила для своего поддерева. Не менять молча продуктовые требования, стек или архитектуру. При необходимом отклонении сначала объяснить причину, последствия и запросить решение пользователя.

## 3. Архитектурные границы

Если при создании приложения не появятся более сильные ограничения, использовать упрощённую Clean Architecture без лишних проектов:

- **Domain** — entities, value objects и бизнес-правила; не зависит от UI, EF Core или Infrastructure;
- **Application** — use cases и вертикальные срезы, commands/queries, DTO, validators и контракты; не зависит от UI и конкретного database provider;
- **Infrastructure** — EF Core, конфигурации сущностей, SQLite/PostgreSQL, migrations, внешние интеграции и реализации контрактов Application;
- **Web** — Blazor components, routing, composition root, dependency injection и представление.

Для небольшого приложения Application и Web допустимо разместить в одном проекте, если зависимости и каталоги сохраняют эти границы. Рекомендуемая, пока не созданная структура:

```text
src/
  HomeServicesDashboard.Domain/
  HomeServicesDashboard.Application/
  HomeServicesDashboard.Infrastructure/
  HomeServicesDashboard.Web/
tests/
  HomeServicesDashboard.UnitTests/
  HomeServicesDashboard.IntegrationTests/
  HomeServicesDashboard.ComponentTests/
```

Правила зависимостей:

- Domain не ссылается на остальные слои;
- Application ссылается только на Domain и собственные абстракции;
- Infrastructure реализует контракты внутренних слоёв и может ссылаться на Application и Domain;
- Web является composition root и собирает реализации через DI;
- Blazor components не работают с `DbContext` напрямую;
- бизнес-правила не размещаются в Razor markup или code-behind;
- не добавлять generic repository поверх EF Core без конкретной проверяемой необходимости;
- не создавать абстракции, extension points и проекты «на будущее» без текущего use case.

## 4. Vertical Slice Architecture

Группировать Application-код прежде всего по пользовательской функции, а не по техническим типам. Целевой план каталогов:

```text
Features/
  Services/
    GetServices/
    CreateService/
    UpdateService/
    DeleteService/
    ToggleServiceActivity/
  Categories/
    GetCategories/
    ManageCategories/
```

Внутри среза держать рядом относящиеся к нему command/query, handler или use-case service, request/response DTO, mapping и `FluentValidation` validator. Тесты размещать рядом только если проект примет такой подход; иначе зеркалировать срез в соответствующем test project так, чтобы связь была очевидна.

Не добавлять MediatR автоматически. Обычные handlers/use-case services и DI являются достаточным решением, пока дополнительная dependency не даёт измеримой пользы.

## 5. Модель данных

Планируемая сущность домашнего сервиса содержит данные следующего назначения: `Id`, `Name`, `Description`, `Url`, `Category`, `Icon`, `IsActive`, `SortOrder`, `CreatedAtUtc` и `UpdatedAtUtc`. До реализации не считать точные CLR-типы, nullability, максимальные длины, форму `Category` и формат `Icon` утверждёнными. При появлении модели согласовать ограничения между Domain, validators, EF configuration и UI.

- Считать URL и все текстовые поля недоверенным вводом.
- Нормализовать URL единообразно и принимать только абсолютные URL с явно разрешёнными схемами, обычно `http` и `https`.
- Задать явные максимальные длины строк и одинаково проверять их на server boundary и в persistence configuration.
- Хранить время в UTC; предпочтительно использовать `DateTimeOffset`, если существующий код не установит другой тип.
- Не помещать SQLite-specific SQL в Domain или Application; учитывать различия типов, сортировки, сравнения строк и concurrency между SQLite и PostgreSQL.
- EF Core configuration держать отдельно от доменной модели.
- Изменения схемы оформлять migrations. Не редактировать уже применённую migration без явной причины и согласованного плана.
- Не применять `EnsureCreated` в production. Перед destructive migration предупредить пользователя, описать потерю данных и способ резервного копирования/отката.

## 6. Blazor и UI

- Использовать Blazor Web App с Interactive Server и явно учитывать границу prerendering/interactive rendering.
- Не обращаться к browser-only API и JS interop до появления интерактивного контекста.
- Не хранить изменяемое пользовательское состояние в singleton services и не допускать утечки состояния между circuits.
- Освобождать `IDisposable`/`IAsyncDisposable`, event subscriptions и прочие ресурсы; обрабатывать cancellation и разрыв circuit.
- Для операций данных показывать состояния loading, empty, validation error и unexpected error.
- Делать components небольшими и сфокусированными; выносить переиспользуемое состояние из UI только при реальной необходимости.
- Обеспечивать responsive layout, видимый keyboard focus, корректные labels и полную работу с клавиатуры.
- Внешние ссылки открывать безопасно. При `target="_blank"` обязательно задавать `rel="noopener noreferrer"`.
- Не использовать `MarkupString` или иной вывод непроверенного HTML из пользовательских данных.
- Последовательно применять components и design tokens выбранной UI-библиотеки.

## 7. Валидация и обработка ошибок

- Применять FluentValidation на границе каждого изменяющего use case. Client-side проверка улучшает UX, но не заменяет обязательную server-side validation.
- Отображать validation errors рядом с соответствующими полями и сохранять введённые пользователем данные при исправлении.
- Моделировать ожидаемые результаты — not found, conflict и validation failure — явно; не использовать exceptions для обычного control flow.
- Не показывать пользователю stack trace, SQL, имена внутренних типов и другие implementation details.
- Логировать unexpected exceptions с достаточным контекстом и возвращать безопасное сообщение.
- Принимать и передавать `CancellationToken` по всей цепочке async I/O вызовов.

## 8. Логирование

- Использовать `ILogger<T>`; компоненты приложения не должны зависеть напрямую от API Serilog.
- Применять structured message templates: `logger.LogInformation("Service {ServiceId} updated", serviceId)`, без string interpolation в шаблоне.
- Не логировать passwords, tokens, cookies, connection strings, secrets или полные чувствительные пользовательские данные.
- Выбирать уровни по назначению: `Trace`/`Debug` для диагностики, `Information` для значимых успешных событий, `Warning` для ожидаемых отклонений, `Error` для неуспешных операций, `Critical` для отказа приложения.
- Не писать лог на каждый component render. Добавлять correlation/trace identifiers только там, где они помогают связать операцию и диагностику.

## 9. Конфигурация и секреты

Реальные configuration sections пока не существуют; не придумывать их имена как действующие. После добавления `appsettings*.json` обновить этот раздел фактическими именами секций.

- В `appsettings.json` хранить только безопасные defaults; `appsettings.Development.json` использовать для локальных несекретных настроек.
- Production values передавать через environment variables; вложенные ключи разделять двойным подчёркиванием, например `<Section>__<Key>`.
- Не коммитить secrets. Для локальной разработки допустим `dotnet user-secrets` после настройки `UserSecretsId`.
- Привязывать конфигурацию к typed Options, валидировать её при startup и завершать запуск с понятной ошибкой при отсутствии обязательного значения.
- Перед фиксацией изменений проверять diff на credentials, tokens, private keys и реальные connection strings.

## 10. Безопасность

- Разрешать для переходов только поддерживаемые URL schemes; блокировать `javascript:`, `data:` и неоднозначные/относительные внешние адреса, если use case не требует иного.
- Полагаться на стандартное Razor encoding и не обходить его для пользовательского текста; предотвращать XSS и unsafe navigation.
- Не отключать antiforgery и другие ASP.NET Core protections без задокументированной причины и компенсирующей меры.
- Проектировать create/update/delete/toggle operations так, чтобы позже можно было добавить authorization policy без переписывания бизнес-логики.
- Не выводить secrets в UI, logs или error responses и не ослаблять security headers без проверяемой необходимости.

## 11. Тестирование

Использовать xUnit и стандартные `Assert` во всех test projects; не добавлять FluentAssertions без отдельного решения. Целевая пирамида:

1. unit tests для Domain rules и validators;
2. tests для handlers/use-case services каждого vertical slice;
3. integration tests EF Core с реальной изолированной SQLite database, не с EF Core InMemory;
4. bUnit tests для критичных Blazor components;
5. минимальные end-to-end или smoke tests только после появления соответствующей инфраструктуры.

Обязательные сценарии: получение активных сервисов; filtering/grouping по категориям; создание корректного сервиса; отклонение некорректного URL; update; delete; toggle активности; empty list; loading failure; сортировка по `SortOrder` с детерминированным дополнительным ключом.

Тесты должны быть детерминированными, не зависеть от порядка запуска и изолировать данные. Для SQLite использовать отдельный temporary database или независимое in-memory connection на тест с открытым соединением на всё время теста. Никогда не подключать tests к production database. Исправление дефекта по возможности сопровождать regression test; не ослаблять assertions ради прохождения pipeline.

## 12. Команды разработки

В текущем репозитории нет solution или project files, поэтому restore, build, test, format, run и EF Core команды сейчас не определены. Не сообщать об их успешном выполнении. Доступен SDK .NET `10.0.302`, но `global.json` отсутствует.

Если проект будет создан с рекомендуемыми выше именами, следующие команды являются **шаблонами плана** и должны быть проверены и актуализированы по фактическим путям:

```powershell
dotnet restore .\HomeServicesDashboard.slnx
dotnet build .\HomeServicesDashboard.slnx --no-restore
dotnet test .\HomeServicesDashboard.slnx --no-build
dotnet format .\HomeServicesDashboard.slnx --verify-no-changes --no-restore
dotnet run --project .\src\HomeServicesDashboard.Web\HomeServicesDashboard.Web.csproj
dotnet ef migrations add <MigrationName> --project .\src\HomeServicesDashboard.Infrastructure\HomeServicesDashboard.Infrastructure.csproj --startup-project .\src\HomeServicesDashboard.Web\HomeServicesDashboard.Web.csproj --output-dir Persistence\Migrations
dotnet ef database update --project .\src\HomeServicesDashboard.Infrastructure\HomeServicesDashboard.Infrastructure.csproj --startup-project .\src\HomeServicesDashboard.Web\HomeServicesDashboard.Web.csproj
```

`dotnet ef` предполагает, что необходимые EF tooling/packages уже явно добавлены проектом; не устанавливать их молча. Команды Docker build/run/Compose сейчас отсутствуют и могут быть зафиксированы только после создания и проверки `Dockerfile`, database path, ports и Compose-файла.

После изменения запускать минимально достаточные targeted tests и build затронутых проектов. Перед завершением существенной задачи запускать полный build и test solution; отдельно сообщать точные команды, результат и пропущенные проверки.

## 13. Docker

До появления контейнерных файлов считать эти правила планом:

- использовать pinned .NET 10 SDK/runtime images и multi-stage build;
- запускать приложение не от `root`, если выбранный base image и deployment environment это поддерживают;
- не копировать secrets и локальные settings в image;
- хранить SQLite file вне writable container layer в подключаемом volume и документировать точный container path после его выбора;
- добавлять `HEALTHCHECK` только при наличии проверенного health endpoint;
- корректно обрабатывать graceful shutdown и cancellation;
- передавать database provider и connection string через environment, не встраивая их в image.

После создания Docker-сценария добавить в раздел 12 проверенные build/run или Compose-команды и проверить сохранность данных после пересоздания container.

## 14. Стиль C#

- Следовать фактическому `.editorconfig` и analyzers после их появления. Не считать отсутствующие правила настроенными.
- В каждом проекте включать nullable reference types и implicit usings согласно заданному стеку.
- Именовать async methods с суффиксом `Async`; не использовать `async void`, кроме UI event handlers.
- Принимать `CancellationToken` в I/O operations и не заменять переданный token на `CancellationToken.None`.
- Использовать `DateTimeOffset` для новых UTC timestamps, пока проект не установит другой единый тип.
- Предпочитать ясный код компактным трюкам; комментарии должны объяснять причину, а не пересказывать выражение.
- Добавлять XML documentation для публичных контрактов только там, где она уточняет поведение, ограничения или ошибки.
- Не подавлять compiler/analyzer warnings без локального объяснения причины. Не форматировать массово файлы вне задачи.

## 15. Правила внесения изменений агентом

- До правки изучить соседний код, project references, tests, namespace и naming conventions.
- Ограничить diff задачей пользователя; сохранять незакоммиченные изменения и не применять destructive Git commands.
- Сохранять backward compatibility, если пользователь не запросил обратное; не менять public contracts без необходимости.
- Не обновлять packages, SDK или target framework попутно и не добавлять dependency без обоснованной пользы.
- Добавлять или обновлять tests для изменённого поведения.
- Не редактировать несвязанные файлы и не маскировать существующие сбои.
- В отчёте честно перечислять выполненные и невыполненные проверки. Отдельно предупреждать о migrations, breaking changes, риске потери данных и manual steps.

## 16. Definition of Done

Задача завершена, когда одновременно выполнены применимые условия:

- требуемое поведение реализовано, а архитектурные границы сохранены;
- недоверенный ввод валидируется на server boundary;
- ожидаемые и unexpected errors обработаны безопасно;
- значимые события логируются без утечки secrets;
- tests добавлены или обновлены и изолируют данные;
- build и относящиеся к задаче tests проходят;
- configuration и documentation актуализированы;
- существующий Docker-сценарий проверен и не сломан;
- diff не содержит случайных или несвязанных правок.

Если условие неприменимо или проверку нельзя выполнить, явно указать это в отчёте, а не считать её пройденной.

## 17. Формат отчёта агента

В конце задачи кратко сообщить:

- что изменено и какие ключевые решения приняты;
- какие файлы затронуты;
- какие точные verification commands выполнены и каков результат;
- какие проверки не выполнены и почему;
- какие ограничения, risks, migrations, breaking changes или manual steps остались.
