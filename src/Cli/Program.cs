using Core;
using Core.Domain;
using Core.Reports;

var baseItems = SampleData.Books().ToList();
IEnumerable<BookCopy> items = baseItems;

var command = args.FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal)) ?? "report-top";

switch (command)
{
    case "report-top":
        PrintLines(ReportService.TopByQuantity(items, 5));
        break;

    case "report-low":
        PrintLines(ReportService.LowStock(items, 1));
        break;

    case "report-groups":
        foreach (var g in ReportService.ByUnit(items))
            Console.WriteLine($" {g.Key,-15} позицій: {g.Count,3} сумарно: {g.TotalQuantity,6}");
        break;

    case "report-sum":
    {
        var t = ReportService.Totals(items);
        Console.WriteLine($" позицій {t.Items}, всього {t.Total}, середнє {t.Average:F2}, макс {t.Max}");
        break;
    }

    case "report-deferred":
        RunDeferredDemo(baseItems);
        break;

    case "report-bonus":
        RunBonusDemo(baseItems);
        break;

    default:
        Console.WriteLine("report-top | report-low | report-groups | report-sum | report-deferred | report-bonus");
        break;
}

static void PrintLines(IReadOnlyList<StockLine> lines)
{
    foreach (var l in lines)
        Console.WriteLine($" {l.Sku,-10} {l.Name,-30} {l.Quantity,5} {l.Unit}");
}

static void RunDeferredDemo(IEnumerable<BookCopy> initialSnapshot)
{
    var source = initialSnapshot.ToList();
    var query = source.Where(c => c.IsIssued);

    Console.WriteLine($"Виданих до змін: {query.Count()}");

    source.Add(BookCopy.Create("tmp00001", "978-0-13-999999-9", "Тимчасова книга", isIssued: true));
    Console.WriteLine($"Виданих після змін: {query.Count()}");

    var snapshot = query.ToList();
    source.Clear();
    Console.WriteLine($"У знімку лишилось: {snapshot.Count}");
}

static void RunBonusDemo(List<BookCopy> copies)
{
    var loans = ReportService.SampleLoans(copies);

    Console.WriteLine("=== 1. Join та GroupJoin ===");
    foreach (var m in ReportService.JoinLoans(copies, loans))
        Console.WriteLine($"  Join:      {m.CopyId,-10} читач: {m.ReaderId,-6} днів: {m.DaysOverdue,3}");

    foreach (var gj in ReportService.GroupJoinLoans(copies, loans).Take(5))
        Console.WriteLine($"  GroupJoin: {gj.CopyId,-10} видач: {gj.LoansCount,2} сума днів: {gj.TotalDays,4}");

    Console.WriteLine("\n=== 2. Власний метод-розширення TopBy<T> (2 звіти) ===");
    Console.WriteLine("  Топ-3 вільних:");
    PrintLines(ReportService.TopAvailableExtension(copies, 3));
    Console.WriteLine("  Топ-3 виданих:");
    PrintLines(ReportService.TopIssuedExtension(copies, 3));

    Console.WriteLine("\n=== 3. Синтаксис запитів (query syntax) ===");
    foreach (var g in ReportService.ByUnitQuerySyntax(copies))
        Console.WriteLine($"  {g.Key,-15} позицій: {g.Count,3} сумарно: {g.TotalQuantity,6}");

    Console.WriteLine("\n=== 4. Stopwatch на 100 000 записів ===");
    var bench = ReportService.Benchmark100k();
    Console.WriteLine($"  Без проміжного ToList(): {bench.WithoutMidToListMs} мс | З проміжним ToList(): {bench.WithMidToListMs} мс (рядків: {bench.TotalRows})");
}