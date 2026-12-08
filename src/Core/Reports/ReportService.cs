using System.Diagnostics;
using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    private static int StockScore(BookCopy copy) => copy.IsIssued ? 0 : 1;

    // 1) Фільтр + сортування + проєкція у DTO
    public static IReadOnlyList<StockLine> LowStock(IEnumerable<BookCopy> source, int threshold) =>
        source
            .Where(c => StockScore(c) < threshold)
            .OrderBy(c => StockScore(c))
            .ThenBy(c => c.Id, StringComparer.Ordinal)
            .Select(c => new StockLine(c.Id, c.Title, StockScore(c), c.IsIssued ? "видано" : "прим"))
            .ToList();

    // 2) Топ-N зі стабільним порядком
    public static IReadOnlyList<StockLine> TopByQuantity(IEnumerable<BookCopy> source, int n) =>
        source
            .OrderByDescending(c => StockScore(c))
            .ThenBy(c => c.Id, StringComparer.Ordinal)
            .Take(n)
            .Select(c => new StockLine(c.Id, c.Title, StockScore(c), c.Isbn))
            .ToList();

    // 3) Групування за ключем + агрегати всередині групи
    public static IReadOnlyList<GroupSummary> ByUnit(IEnumerable<BookCopy> source) =>
        source
            .GroupBy(c => c.Isbn, StringComparer.OrdinalIgnoreCase)
            .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(c => StockScore(c))))
            .OrderByDescending(s => s.TotalQuantity)
            .ThenBy(s => s.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();

    // 4) Агрегати з безпечною обробкою порожньої послідовності
    public static (int Items, int Total, double Average, int Max) Totals(IEnumerable<BookCopy> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0, 0d, 0)
            : (list.Count, list.Sum(StockScore), list.Average(StockScore), list.Max(StockScore));
    }

    // Дод. 1: Join та GroupJoin двох колекцій
    public static IReadOnlyList<LoanLine> JoinLoans(
        IEnumerable<BookCopy> copies,
        IEnumerable<(string CopyId, string ReaderId, int Days)> loans) =>
        copies.Join(
                loans,
                copy => copy.Id,
                loan => loan.CopyId,
                (copy, loan) => new LoanLine(copy.Id, loan.ReaderId, loan.Days))
            .ToList();

    public static IReadOnlyList<CopyLoansSummary> GroupJoinLoans(
        IEnumerable<BookCopy> copies,
        IEnumerable<(string CopyId, string ReaderId, int Days)> loans) =>
        copies.GroupJoin(
                loans,
                copy => copy.Id,
                loan => loan.CopyId,
                (copy, group) =>
                {
                    var items = group.ToList();
                    return new CopyLoansSummary(copy.Id, copy.Title, items.Count, items.Sum(x => x.Days));
                })
            .OrderByDescending(x => x.TotalDays)
            .ThenBy(x => x.CopyId, StringComparer.Ordinal)
            .ToList();

    public static IReadOnlyList<(string CopyId, string ReaderId, int Days)> SampleLoans(IEnumerable<BookCopy> copies) =>
        copies
            .Take(4)
            .Select((c, idx) => (c.Id, $"R-0{idx + 1}", (idx + 1) * 3))
            .Concat(copies.Take(2).Select(c => (c.Id, "R-05", 5)))
            .ToList();

    // Дод. 2: Власний метод-розширення TopBy<T> у двох звітах
    public static IEnumerable<T> TopBy<T>(this IEnumerable<T> source, Func<T, int> keySelector, int n)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        if (n <= 0) return [];

        return source
            .OrderByDescending(keySelector)
            .Take(n);
    }

    public static IReadOnlyList<StockLine> TopAvailableExtension(IEnumerable<BookCopy> source, int n) =>
        source
            .TopBy(c => c.IsIssued ? 0 : 1, n)
            .Select(c => new StockLine(c.Id, c.Title, StockScore(c), "вільні"))
            .ToList();

    public static IReadOnlyList<StockLine> TopIssuedExtension(IEnumerable<BookCopy> source, int n) =>
        source
            .TopBy(c => c.IsIssued ? 1 : 0, n)
            .Select(c => new StockLine(c.Id, c.Title, c.IsIssued ? 1 : 0, "видані"))
            .ToList();

    // Дод. 3: Синтаксис запитів (query syntax)
    public static IReadOnlyList<GroupSummary> ByUnitQuerySyntax(IEnumerable<BookCopy> source)
    {
        var query =
            from copy in source
            group copy by copy.Isbn into g
            let availableSum = g.Sum(c => StockScore(c))
            orderby availableSum descending, g.Key ascending
            select new GroupSummary(g.Key, g.Count(), availableSum);

        return query.ToList();
    }

    // Дод. 4: Stopwatch на 100 000 записів
    public static BenchmarkSummary Benchmark100k()
    {
        var generated = Enumerable.Range(1, 100_000)
            .Select(i => BookCopy.Create($"C-{i:D6}", $"978-0-{(i % 90) + 10:D2}-001", $"Книга {i}", i % 2 == 0))
            .ToList();

        var swWithout = Stopwatch.StartNew();
        var r1 = generated
            .Where(c => !c.IsIssued)
            .OrderBy(c => c.Title, StringComparer.Ordinal)
            .ThenBy(c => c.Id, StringComparer.Ordinal)
            .Select(c => new StockLine(c.Id, c.Title, 1, c.Isbn))
            .ToList();
        swWithout.Stop();

        var swWith = Stopwatch.StartNew();
        var r2 = generated
            .Where(c => !c.IsIssued)
            .ToList()
            .OrderBy(c => c.Title, StringComparer.Ordinal)
            .ThenBy(c => c.Id, StringComparer.Ordinal)
            .Select(c => new StockLine(c.Id, c.Title, 1, c.Isbn))
            .ToList();
        swWith.Stop();

        return new BenchmarkSummary(swWithout.ElapsedMilliseconds, swWith.ElapsedMilliseconds, r1.Count + r2.Count);
    }
}