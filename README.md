# CrossApp

Наскрізний навчальний проєкт з дисципліни «Крос-платформне програмування».

## Предметна область
* **Назва:** Бібліотека
* **Сутність та сервіси:** `BookCopy` (примірник видання з інваріантами та станом видачі `IsIssued`), `LendingService` (бізнес-операції видачі, повернення, пошуку та імпорту), `ReportService` (аналітичні звіти засобами LINQ to Objects).
* **DTO звітності та обміну:** незмінні `record`-типи `StockLine`, `GroupSummary`, `MovementLine`, `ProductMovementSummary`, `BenchmarkResult`, а також `BookDto`.
* **Призначення:** Отримання аналітичних звітів про стан фонду та видач через `IEnumerable<T>` у вигляді `record`-DTO з відв'язкою від консолі, сховища та внутрішньої доменної моделі.

## Звіти через LINQ (Лабораторна робота № 7)

### Що реалізовано в `Core`
* **DTO звітів (`src/Core/Reports/StockLine.cs`, `GroupSummary.cs`):** незмінні `record`-типи, зручні для передачі контрактів та порівняння у модульних тестах.
* **Аналітичні запити (`src/Core/Reports/ReportService.cs`):** приймають `IEnumerable<T>` і повертають `IReadOnlyList<DTO>` (або іменований кортеж для агрегатів):
  1. Фільтрація, сортування за двома ключами (`OrderBy` + `ThenBy` із `StringComparer.Ordinal`) та проєкція в `StockLine` (`LowStock`).
  2. Стабільний топ-N (`OrderByDescending` + `ThenBy` із `StringComparer.Ordinal` + `Take(n)` + проєкція в `StockLine`, `TopByQuantity`).
  3. Групування за ключем без урахування регістру (`GroupBy(..., StringComparer.OrdinalIgnoreCase)`), агрегати всередині групи (`Count()`, `Sum(...)`) і сортування підсумків у `GroupSummary` (`ByUnit`).
  4. Агрегати (`Count`, `Sum`, `Average`, `Max`) у вигляді іменованого кортежу `(int Items, int Total, double Average, int Max)` із безпечною обробкою порожньої послідовності (без `InvalidOperationException` на порожньому джерелі, з коректним `double` для середнього).
* **Тестові дані (`src/Core/SampleData.cs`):** розширено до 15–20 записів із кількома групами/категоріями та позиціями нижче порогу, щоб звіти групування і дефіциту були показовими.

### Відкладене виконання та підкоманди в `Cli`
* **Відкладене виконання:** Запит типу `source.Where(...)` описує послідовність дій, але виконується лише під час ітерації або виклику завершального оператора (`Count()`, `ToList()`, `ToArray()`, `Sum()`, `First()`). У демонстрації `var query = source.Where(...);` спочатку обчислюється через `query.Count()`, потім після зміни джерела (`source.Add(...)`) повторний `query.Count()` повертає інше значення, оскільки читає оновлений стан послідовності; натомість `var snapshot = query.ToList();` матеріалізує результат у пам'яті, тому після `source.Clear()` `snapshot.Count` не змінюється.
* **Підкоманди (`src/Cli/Program.cs`):** реалізовано через `switch` (`report-top`, `report-low`, `report-groups`, `report-sum`, `report-deferred`, `report-bonus`), без `Where` і `GroupBy` у `Program.cs` та з коректним ігноруванням прапорця `--file` при визначенні назви звіту.

### Додаткові завдання
1. **`Join` та `GroupJoin`:** з'єднання двох колекцій із проєкцією у зведені `record`-DTO (`Join` повертає лише збіги ключів, `GroupJoin` зберігає елементи зовнішньої послідовності навіть без відповідників).
2. **Власний метод-розширення `TopBy<T>`:** узагальнений метод `TopBy<T>(this IEnumerable<T> source, Func<T, int> keySelector, int n)`, застосований у двох звітах.
3. **Синтаксис запитів vs методний синтаксис:** реалізовано звіт групування через `from ... group ... into ... orderby ... select`. Методний ланцюжок зручніший для послідовних кроків (`Where` -> `OrderBy` -> `ThenBy` -> `Take` -> `Select`), які читаються зліва направо, а query syntax наочний, коли в центрі стоїть групування з проміжними агрегатами (`let` / `g.Sum(...)`). Компілятор перекладає обидва варіанти в оператори LINQ to Objects.
4. **Замір часу через `Stopwatch` на 100 000 записів:** порівняно виконання ланцюжка без проміжного `ToList()` і з `ToList()` у середині ланцюжка (додаткові проміжні алокації та матеріалізація).

## Структура проєкту
```text
CrossApp/
├── README.md
├── src/
│   ├── Core/
│   │   ├── Abstractions/   # IBookStore, INotificationSink
│   │   ├── Domain/         # BookCopy та доменні сутності з інваріантами
│   │   ├── Dto/            # BookDto, ReaderDto, ImportResult<T>
│   │   ├── Events/         # BookChangeKind, BookChangedEventArgs
│   │   ├── Reports/        # StockLine, GroupSummary, ReportService
│   │   ├── Services/       # LendingService
│   │   ├── Storage/        # InMemoryBookStore, FileBookStore, CachingBookStore
│   │   └── SampleData.cs   # Набір даних (15-20 записів)
│   └── Cli/
│       ├── Notifications/  # ConsoleSink, FileSink
│       └── Program.cs      # Підкоманди report-*, форматований вивід, демо відкладеного виконання

# Збірка рішення
dotnet build

# Базові звіти
dotnet run --project src/Cli -- report-top
dotnet run --project src/Cli -- report-low
dotnet run --project src/Cli -- report-groups
dotnet run --project src/Cli -- report-sum

# Демонстрація відкладеного виконання та додаткових завдань
dotnet run --project src/Cli -- report-deferred
dotnet run --project src/Cli -- report-bonus