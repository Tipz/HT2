# Шаг 4. Методология цепочки промптов

## Выбранная сложная задача

Для демонстрации Chain-of-Thought выбрана реальная сквозная задача разработки сайта:

> Реализовать первый MVP Home Services Dashboard: безопасный каталог домашних сервисов с категориями, CRUD-операциями, переключением активности, Blazor-интерфейсом, хранением в SQLite и автоматизированными тестами.

Задача является сложной, потому что затрагивает все слои приложения, схему базы данных, недоверенный пользовательский ввод, UI-состояния, логирование, контейнеризацию и разные уровни тестирования.

В отчёте Chain-of-Thought представлен как **воспроизводимая цепочка внешних шагов, промптов, решений и проверяемых результатов**. Каждый следующий промпт использует артефакты предыдущего шага. Это позволяет проверить ход разработки, не подменяя его одним большим запросом «создай всё приложение».

```text
Требования
    ↓
Архитектурный план
    ↓
Domain и бизнес-правила
    ↓
Application use cases
    ↓
EF Core и SQLite
    ↓
Blazor UI
    ↓
Тестирование и приёмка
```

## Шаг 1. Анализ требований и архитектурный план

### Цель

Определить границы MVP, зависимости проектов, модель данных, основные пользовательские сценарии и проверяемые критерии готовности до написания кода.

### Использованный промпт

```text
Role (Роль):
Ты — ведущий .NET-архитектор, знакомый с Clean Architecture, Vertical Slice Architecture и Blazor Interactive Server.

Task (Задача):
Проанализируй требования Home Services Dashboard и составь план реализации первого MVP. Разбей работу по архитектурным слоям и пользовательским сценариям. Код пока не изменяй.

Context (Контекст):
Стек: C#, .NET 10, Blazor Interactive Server, MudBlazor, EF Core 10, SQLite с возможностью перехода на PostgreSQL, FluentValidation, ILogger<T>/Serilog, xUnit, bUnit и Docker. MVP должен показывать активные сервисы, фильтровать их по категориям и поддерживать create/update/delete/toggle. URL и текст являются недоверенным вводом. Нельзя помещать бизнес-логику в Razor или обращаться к DbContext из UI.

Format (Формат):
Дай таблицу этапов с затронутыми слоями, зависимостями, результатом и способом проверки. После таблицы перечисли архитектурные решения, риски и вопросы. Не создавай файлы и не предлагай абстракции без текущего use case.
```

### Полученный результат

- Выбрано разделение solution на `Domain`, `Application`, `Infrastructure` и `Web`.
- Зафиксировано направление зависимостей `Domain <- Application <- Infrastructure/Web`.
- Прикладные сценарии разделены на vertical slices: `GetServices`, `CreateService`, `UpdateService`, `DeleteService`, `ToggleServiceActivity`, `GetCategories` и `ManageCategories`.
- Определены три уровня тестирования: unit, SQLite integration и bUnit component tests.
- Выявлен основной риск безопасности: небезопасные схемы URL и вывод пользовательского HTML.
- Решено не добавлять MediatR и generic repository, потому что для текущего MVP они не дают проверяемой пользы.

### Критерий перехода к следующему шагу

У каждого пользовательского сценария определён владеющий слой, а Domain остаётся независимым от UI, EF Core и конкретной базы данных.

## Шаг 2. Проектирование Domain и правил безопасности

### Цель

Создать модель данных и централизованные бизнес-правила, на которые смогут опираться Application, persistence и UI.

### Использованный промпт

```text
Role (Роль):
Ты — senior C# domain developer, специализирующийся на моделировании бизнес-правил и безопасной обработке пользовательского ввода.

Task (Задача):
Спроектируй и реализуй Domain-модель HomeService и Category. Добавь единые ограничения длины, нормализацию текстовых значений и безопасную нормализацию URL. Покрой критичные правила unit-тестами.

Context (Контекст):
Domain не может зависеть от EF Core, Blazor, Infrastructure или Application. HomeService содержит Id, Name, NormalizedName, Description, Url, NormalizedUrl, CategoryId, Icon, IsActive, SortOrder, CreatedAtUtc и UpdatedAtUtc. Разрешены только абсолютные http/https URL. Для времени используй DateTimeOffset и UTC. Не доверяй входным строкам.

Format (Формат):
Внеси готовые изменения в Domain и UnitTests. Перечисли инварианты, созданные файлы, тестовые сценарии и фактический результат targeted tests. Не используй data annotations EF Core в сущностях.
```

### Полученный результат

- Созданы сущности `HomeService` и `Category` в `src/HomeServicesDashboard.Domain`.
- Ограничения строк централизованы в `ModelLimits.cs`.
- Общая нормализация текста реализована в `TextNormalizer.cs`.
- `ServiceUrlNormalizer.cs` принимает только абсолютные `http`/`https` URL и отклоняет `javascript:`, `data:` и относительные адреса.
- Временные метки представлены через `DateTimeOffset` и обновляются в UTC.
- Добавлены unit-тесты доменной сущности и нормализатора URL.

### Ключевое решение

Нормализованные значения имени и URL хранятся отдельно. Это позволяет единообразно сравнивать данные и проверять конфликты, не привязывая бизнес-правила к особенностям SQLite.

### Критерий перехода к следующему шагу

Domain компилируется независимо, а валидные и опасные URL различаются автоматизированными тестами.

## Шаг 3. Реализация Application use cases

### Цель

Реализовать пользовательские сценарии и server-side validation, не связывая прикладную логику с EF Core и Blazor.

### Использованный промпт

```text
Role (Роль):
Ты — senior application developer для .NET и эксперт по Vertical Slice Architecture и FluentValidation.

Task (Задача):
Реализуй application slices получения, создания, изменения, удаления и переключения активности сервисов, а также получения и управления категориями. Добавь DTO, mapping, validators, контракты хранилищ и явные результаты validation/not found/conflict.

Context (Контекст):
Используй Domain-модель и правила URL из предыдущего шага. Application зависит только от Domain и собственных абстракций. Все изменяющие сценарии обязаны проходить FluentValidation на серверной границе. I/O-методы принимают CancellationToken. Исключения не используются для ожидаемого control flow. Логирование выполняется через ILogger<T> без чувствительных данных.

Format (Формат):
Группируй код по feature slices. Для каждого сценария укажи request/response, ожидаемые исходы, зависимости и тестируемые ветви. Внеси реализацию и сообщи пути файлов и результат targeted tests.
```

### Полученный результат

- Контракты persistence вынесены в `Application/Abstractions`: `IHomeServiceStore`, `ICategoryStore` и `PersistenceResult`.
- Созданы DTO `ServiceDto` и `CategoryDto` и единое mapping-поведение.
- Реализованы все требуемые service slices в `Application/Features/Services`.
- Реализованы чтение и управление категориями в `Application/Features/Categories`.
- `ServiceRequestValidator` выполняет обязательную server-side проверку строк, URL и числовых значений.
- `UseCaseResult` явно представляет success, validation failure, not found и conflict.
- Async-операции передают `CancellationToken` к контрактам хранилищ.

### Ключевое решение

Ожидаемые ошибки представлены result-типами. Благодаря этому Web может показать безопасное сообщение пользователю, не анализируя исключения и не зная деталей persistence.

### Критерий перехода к следующему шагу

Application можно протестировать с подменой контрактов хранилищ; в нём отсутствуют ссылки на EF Core, SQLite и Blazor.

## Шаг 4. Реализация Infrastructure и хранения данных

### Цель

Подключить EF Core и SQLite, реализовать контракты Application, создать migration и проверить полный CRUD на реальной SQLite database.

### Использованный промпт

```text
Role (Роль):
Ты — senior .NET persistence engineer, специализирующийся на EF Core, SQLite и переносимых схемах данных.

Task (Задача):
Реализуй EF Core persistence для HomeService и Category, настрой ограничения и индексы, создай initial migration и integration tests полного workflow. Добавь безопасную инициализацию базы и опциональные demo data.

Context (Контекст):
Реализуй IHomeServiceStore и ICategoryStore из Application. EF configuration должна быть отделена от Domain. Строковые длины обязаны совпадать с ModelLimits и validators. Удаление категории с существующими сервисами не должно приводить к случайной потере данных. Integration tests используют отдельную реальную SQLite database, а не EF Core InMemory. Сохраняй возможность последующей адаптации к PostgreSQL.

Format (Формат):
Внеси изменения в Infrastructure и IntegrationTests. Перечисли таблицы, ключи, индексы, delete behavior, migration, тестовые сценарии и точные команды проверки. Отдельно укажи provider-specific риски.
```

### Полученный результат

- Создан `DashboardDbContext` и отдельные конфигурации `HomeServiceConfiguration` и `CategoryConfiguration`.
- Реализованы `EfHomeServiceStore` и `EfCategoryStore`.
- Добавлена migration `20260728144310_InitialCreate`.
- Ограничения persistence согласованы с Domain; категории и сервисы представлены отдельными таблицами.
- `DatabaseInitializer` применяет migrations по настройке и идемпотентно добавляет demo data только в пустую базу.
- Integration tests проверяют создание, изменение, удаление, toggle, фильтрацию, сортировку и конфликты на SQLite.

### Ключевое решение

Для интеграционных тестов используется изолированная SQLite database. Это проверяет реальные ограничения и поведение SQL, которые EF Core InMemory воспроизвести не способен.

### Критерий перехода к следующему шагу

Все контракты Application реализованы, migration создаёт рабочую схему, а CRUD-сценарии проходят на независимой тестовой базе.

## Шаг 5. Реализация Blazor UI

### Цель

Предоставить адаптивный и безопасный пользовательский интерфейс для просмотра и управления каталогом без нарушения архитектурных границ.

### Использованный промпт

```text
Role (Роль):
Ты — senior Blazor developer и специалист по доступным интерфейсам на MudBlazor.

Task (Задача):
Реализуй главную страницу активных сервисов и страницу управления каталогом. Добавь фильтрацию по категориям, карточки, CRUD-формы, toggle активности и состояния loading/empty/validation error/unexpected error. Покрой критичные компоненты bUnit-тестами.

Context (Контекст):
Используй Application use cases из предыдущих шагов; Blazor-компоненты не обращаются к DbContext. Приложение работает в Interactive Server. Пользовательский текст выводится стандартным Razor encoding. Внешние ссылки разрешены только после server-side validation, а target="_blank" всегда сопровождается rel="noopener noreferrer". Используй только MudBlazor и обеспечь клавиатурную доступность.

Format (Формат):
Внеси изменения в Web и ComponentTests. Перечисли маршруты, компоненты, состояния интерфейса, accessibility/security-решения и результаты bUnit-тестов. Не помещай бизнес-правила в Razor markup.
```

### Полученный результат

- Маршрут `/` реализован в `Components/Pages/Home.razor` и показывает только активные сервисы с фильтрацией по категориям.
- Маршрут `/manage` реализован в `Components/Pages/Manage.razor` и поддерживает управление сервисами и категориями.
- Переиспользуемое отображение сервиса вынесено в `Components/Services/ServiceCard.razor`.
- UI использует MudBlazor и отображает loading, empty и unexpected error states.
- Внешние ссылки открываются с `rel="noopener noreferrer"`; пользовательский HTML не выводится через `MarkupString`.
- bUnit-тесты проверяют безопасную карточку и состояние ошибки загрузки.

### Ключевое решение

UI зависит от application use cases, а не от EF Core. Это сохраняет архитектурную границу, упрощает bUnit-тесты и позволяет в будущем добавить authorization policy без переписывания бизнес-логики.

### Критерий перехода к следующему шагу

Основные сценарии доступны через UI, ошибки представлены безопасно, а компоненты не зависят от `DashboardDbContext`.

## Шаг 6. Интеграция, контейнеризация и приёмочная проверка

### Цель

Собрать все части приложения через dependency injection, проверить конфигурацию и логирование, подготовить Docker-сценарий и выполнить полный набор тестов.

### Использованный промпт

```text
Role (Роль):
Ты — senior .NET release engineer и code reviewer.

Task (Задача):
Проверь готовность MVP Home Services Dashboard. Настрой composition root, typed Database options, Serilog, migrations при запуске, health endpoint и Docker Compose. Затем выполни restore, build, test и format check. Исправляй только дефекты, относящиеся к критериям MVP.

Context (Контекст):
Используй результаты предыдущих пяти шагов. Production-настройки передаются через Database__ConnectionString, Database__ApplyMigrationsAtStartup и Database__SeedDemoData. SQLite-файл контейнера должен храниться в named volume по пути /app/data/home-services.db. Контейнер публикуется на порту 8080. Секреты нельзя включать в image или логи.

Format (Формат):
Представь checklist критериев готовности, список изменённых файлов, точные команды и фактические результаты. Отдельно сообщи о пропущенных проверках, migrations, рисках потери данных, breaking changes и ручных шагах.
```

### Полученный результат

- `Program.cs` стал composition root для Application, Infrastructure, MudBlazor, Serilog и Blazor Interactive Server.
- Настройки базы типизированы в `DatabaseOptions` и валидируются при запуске.
- Добавлен `/health` endpoint.
- Созданы multi-stage `Dockerfile` и `compose.yaml`; SQLite хранится в volume `dashboard-data` по пути `/app/data/home-services.db`.
- В `README.md` задокументированы запуск, конфигурация, EF Core migrations и Docker Compose.
- Полный тестовый запуск подтвердил работоспособность Domain, Application, Infrastructure и Web.

## Фактическая проверка результата

28 июля 2026 года из корня репозитория выполнена команда:

```powershell
dotnet test .\HomeServicesDashboard.slnx --no-restore
```

Результат:

| Набор тестов | Пройдено | Не пройдено | Пропущено |
| --- | ---: | ---: | ---: |
| `HomeServicesDashboard.UnitTests` | 11 | 0 | 0 |
| `HomeServicesDashboard.IntegrationTests` | 6 | 0 | 0 |
| `HomeServicesDashboard.ComponentTests` | 3 | 0 | 0 |
| **Итого** | **20** | **0** | **0** |

Команда завершилась с кодом `0`. Во время запуска были также успешно собраны четыре production-проекта и три test projects для `net10.0`.

Docker Compose в рамках этого шага отчёта повторно не запускался, поэтому его текущая работоспособность подтверждается файлами проекта и документацией, но не новым фактическим запуском.

## Сводка цепочки

| Шаг | Вход | Проверяемый результат |
| ---: | --- | --- |
| 1 | Требования и стек | Архитектурный план и границы MVP |
| 2 | План и правила безопасности | Domain-модель, URL normalization, unit tests |
| 3 | Domain-контракты | Application slices, validation и result-типы |
| 4 | Application abstractions | EF Core/SQLite, migration и integration tests |
| 5 | Готовые use cases | Blazor UI, безопасные ссылки и bUnit tests |
| 6 | Все реализованные слои | DI, configuration, Docker и 20 пройденных тестов |

## Вывод

Цепочка из шести специализированных промптов сделала сложную задачу управляемой: каждый этап имел ограниченную область, явный результат и критерий проверки. Ошибки архитектуры можно было обнаружить до реализации следующего слоя, а требования безопасности URL и server-side validation были заложены до создания UI.

В отличие от одного большого промпта, такая последовательность сохраняет контекст между этапами и даёт проверяемые промежуточные артефакты: модель, use cases, persistence, UI и тесты. Итог подтверждён полным запуском 20 автоматизированных тестов.
