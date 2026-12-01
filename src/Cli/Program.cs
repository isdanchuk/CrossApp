using Cli.Notifications;
using Core;
using Core.Dto;
using Core.Events;
using Core.Services;
using Core.Storage;

Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА 6: Доменні події, Action/Func, лямбди ===");
Console.WriteLine("Предметна область: Бібліотека\n");

// Підготовка шляху до лог-файлу
var logPath = Path.Combine(AppContext.BaseDirectory, "logs", "app.log");
Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
File.WriteAllText(logPath, string.Empty); // Очищаємо лог перед демонстрацією

// Створюємо сховище та сервіс (також підключаємо ConsoleSink для Додаткового завдання 1)
var store = new InMemoryBookStore(SampleData.Books());
var sink = new ConsoleSink();
var service = new LendingService(store, sink);

// Крок 3. Перший підписник (локальний метод для можливості відписки)
void OnBookChanged(object? sender, BookChangedEventArgs e)
{
    var details = e.Kind switch
    {
        BookChangeKind.CopyIssued => $"видано читачу {e.ReaderId} до {e.DueDate:dd.MM.yyyy}",
        BookChangeKind.CopyReturned => $"повернуто від читача {e.ReaderId}",
        _ => "оновлення фонду"
    };

    var line = $"{e.At:HH:mm:ss} {e.Kind,-13} {e.CopyId,-6} -> {details}";
    Console.WriteLine(line);
    File.AppendAllText(logPath, line + Environment.NewLine);
}

service.Changed += OnBookChanged;

// Крок 4. Другий підписник — лямбда із замиканням над локальною змінною
int changes = 0;
service.Changed += (_, _) => changes++;

// Крок 5. Сценарій успішних змін + відписка
Console.WriteLine("--- Крок 5: Операції та відписка ---");
var created = service.AddBook("B-101", "978-966-01", "Кобзар", 1840, "Т. Шевченко", 3);
service.IssueCopy(created.Id, "Reader-01");
Console.WriteLine($"Подій отримано після 2 операцій: {changes}\n");

// Відписуємо перший обробник
service.Changed -= OnBookChanged;
Console.WriteLine("[Відписка OnBookChanged виконана — далі лог у консоль/файл від події не йде]");
service.ReturnCopy(created.Id, "Reader-01"); // Тиха операція для OnBookChanged
Console.WriteLine($"Подій отримано після тихої операції (працює лише лямбда-лічильник): {changes}\n");

// Повернемо підписку для перевірки відмови
service.Changed += OnBookChanged;

// Крок 6. Сценарій відмови (порушення інваріанту — подія НЕ має виникнути)
Console.WriteLine("--- Крок 6: Сценарій відмови ---");
try
{
    service.IssueCopy("B-999-NON-EXISTENT", "Reader-02");
}
catch (Exception ex)
{
    Console.WriteLine($"[Очікувана помилка]: {ex.Message}");
}
Console.WriteLine($"Лічильник подій після помилки не змінився: {changes}\n");

// Крок 7. Використання Func<Book, bool> замість події
Console.WriteLine("--- Крок 7: Пошук через Func<Book, bool> (де залишилось < 2 примірників) ---");
var rareBooks = service.FindAll(b => b.IsIssued);
foreach (var b in rareBooks)
{
    Console.WriteLine($"- {b.Id}: «{b.Title}» (доступно: {b.IsIssued})");
}

// Додаткове завдання 2: Action<string> для звіту про пропущені рядки при імпорті
Console.WriteLine("\n--- Додаткове завдання 2: Імпорт із Action<string> для пропущених записів ---");
var batch = new List<BookDto>
{
    new("B-201", "978-111", "Clean Code 2", 2024, "R. Martin"),
    new("B-202", "", "Битий запис без ISBN", 2024, null) // викличе помилку інваріанту
};

int addedCount = service.ImportBooks(batch, skippedReason =>
    Console.WriteLine($"[Звіт імпорту -> Action]: {skippedReason}"));
Console.WriteLine($"Успішно імпортовано книг: {addedCount}");
Console.WriteLine($"\nШлях до лог-файлу: {logPath}");