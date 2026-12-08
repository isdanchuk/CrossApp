using System.Diagnostics;
using Core.Domain;

namespace Core.Reports;

public sealed record MovementLine(
    string Sku,
    int Delta);

public sealed record ProductMovementSummary(
    string Sku,
    string Name,
    int MovementsCount,
    int TotalDelta);

public sealed record BenchmarkResult(
    long WithoutMidToListMs,
    long WithMidToListMs,
    int TotalLines);

public static class ReportService
{
    // 1) Фільтр + сортування + проєкція у DTO
    public static IReadOnlyList<StockLine> LowStock(IEnumerable<Product> source, int threshold) =>
        source
            .Where(p => p.Quantity < threshold)
            .OrderBy(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    // 2) Топ-N зі стабільним порядком (основний ключ + другий унікальний ключ)
    public static IReadOnlyList<StockLine> TopByQuantity(IEnumerable<Product> source, int n) =>
        source
            .OrderByDescending(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Take(n)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    // 3) Групування за одиницею виміру (без урахування регістру) + агрегати всередині групи
    public static IReadOnlyList<GroupSummary> ByUnit(IEnumerable<Product> source) =>
        source
            .GroupBy(p => p.Unit, StringComparer.OrdinalIgnoreCase)
            .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(p => p.Quantity)))
            .OrderByDescending(s => s.TotalQuantity)
            .ThenBy(s => s.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();

    // 4) Агрегати з обробкою порожньої послідовності
    public static (int Items, int Total, double Average, int Max) Totals(IEnumerable<Product> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0, 0d, 0)
            : (list.Count, list.Sum(p => p.Quantity), list.Average(p => p.Quantity), list.Max(p => p.Quantity));
    }

    // --- Додаткове завдання 1: Join та GroupJoin двох колекцій ---
    public static IReadOnlyList<MovementLine> JoinMovements(
        IEnumerable<Product> products,
        IEnumerable<(string ProductId, int Delta)> movements) =>
        products.Join(
                movements,
                product => product.Id,
                movement => movement.ProductId,
                (product, movement) => new MovementLine(product.Sku, movement.Delta))
            .ToList();

    public static IReadOnlyList<ProductMovementSummary> GroupJoinMovements(
        IEnumerable<Product> products,
        IEnumerable<(string ProductId, int Delta)> movements) =>
        products.GroupJoin(
                movements,
                product => product.Id,
                movement => movement.ProductId,
                (product, group) =>
                {
                    var deltas = group.ToList();
                    return new ProductMovementSummary(
                        product.Sku,
                        product.Name,
                        deltas.Count,
                        deltas.Sum(m => m.Delta));
                })
            .OrderByDescending(x => x.TotalDelta)
            .ThenBy(x => x.Sku, StringComparer.Ordinal)
            .ToList();

    // --- Додаткове завдання 2: Власний метод-розширення TopBy<T> у двох звітах ---
    public static IEnumerable<T> TopBy<T>(
        this IEnumerable<T> source,
        Func<T, int> keySelector,
        int n)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        if (n <= 0) return [];

        return source
            .OrderByDescending(keySelector)
            .Take(n);
    }

    public static IReadOnlyList<StockLine> TopByExtension(IEnumerable<Product> source, int n) =>
        source
            .TopBy(p => p.Quantity, n)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    public static IReadOnlyList<StockLine> LeastByExtension(IEnumerable<Product> source, int n) =>
        source
            .TopBy(p => -p.Quantity, n)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();

    // --- Додаткове завдання 3: Синтаксис запитів (query syntax) ---
    public static IReadOnlyList<GroupSummary> ByUnitQuerySyntax(IEnumerable<Product> source)
    {
        var query =
            from product in source
            group product by product.Unit into g
            let totalQty = g.Sum(p => p.Quantity)
            orderby totalQty descending, g.Key ascending
            select new GroupSummary(g.Key, g.Count(), totalQty);

        return query.ToList();
    }

    // --- Додаткове завдання 4: Stopwatch на 100 000 записів ---
    public static BenchmarkResult Benchmark100k()
    {
        var generated = Enumerable.Range(1, 100_000)
            .Select(i => Product.Create(
                $"id-{i:D6}",
                $"SKU-{i:D6}",
                $"Позиція {i}",
                i % 3 == 0 ? "кг" : (i % 2 == 0 ? "шт" : "упак"),
                i % 150))
            .ToList();

        var swWithout = Stopwatch.StartNew();
        var withoutMid = generated
            .Where(p => p.Quantity < 25)
            .OrderBy(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();
        swWithout.Stop();

        var swWith = Stopwatch.StartNew();
        var withMid = generated
            .Where(p => p.Quantity < 25)
            .ToList()
            .OrderBy(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();
        swWith.Stop();

        return new BenchmarkResult(
            swWithout.ElapsedMilliseconds,
            swWith.ElapsedMilliseconds,
            withoutMid.Count + withMid.Count);
    }

    // Допоміжний метод для формування тестових рухів у Cli без Where/GroupBy у Program.cs
    public static IReadOnlyList<(string ProductId, int Delta)> SampleMovements(IEnumerable<Product> source) =>
        source
            .Take(4)
            .Select((p, idx) => (p.Id, idx % 2 == 0 ? 10 : -4))
            .Concat(source.Take(2).Select(p => (p.Id, 5)))
            .ToList();
}