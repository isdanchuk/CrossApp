using Core;
using Core.Domain;
using Core.Reports;

var baseItems = SampleData.Products().ToList();
IEnumerable<Product> items = baseItems;

// Ігноруємо прапорець --file при визначенні підкоманди
var command = args.FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal)) ?? "report-top";

switch (command)
{
    case "report-top":
        Print(ReportService.TopByQuantity(items, 5));
        break;

    case "report-low":
        Print(ReportService.LowStock(items, 10));
        break;

    case "report-groups":
        foreach (var g in ReportService.ByUnit(items))
            Console.WriteLine($" {g.Key,-6} позицій: {g.Count,3} сумарно: {g.TotalQuantity,6}");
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

static void Print(IReadOnlyList<StockLine> lines)
{
    foreach (var l in lines)
        Console.WriteLine($" {l.Sku,-10} {l.Name,-28} {l.Quantity,6} {l.Unit}");
}

static void RunDeferredDemo(IEnumerable<Product> initialSnapshot)
{
    var source = initialSnapshot.ToList();
    var query = source.Where(p => p.Quantity < 10); // запит побудовано, але не виконано

    Console.WriteLine($"Дефіцитних до змін: {query.Count()}");

    source.Add(Product.Create("tmp00001", "SKU-999", "Скоба", "шт", 3));
    Console.WriteLine($"Дефіцитних після змін: {query.Count()}");

    var snapshot = query.ToList();
    source.Clear();
    Console.WriteLine($"У знімку лишилось: {snapshot.Count}");
}

static void RunBonusDemo(List<Product> products)
{
    var movements = ReportService.SampleMovements(products);

    Console.WriteLine("=== 1. Join та GroupJoin ===");
    foreach (var m in ReportService.JoinMovements(products, movements))
        Console.WriteLine($"  Join:      {m.Sku,-10} delta: {m.Delta,4}");

    foreach (var gj in ReportService.GroupJoinMovements(products, movements).Take(5))
        Console.WriteLine($"  GroupJoin: {gj.Sku,-10} рухів: {gj.MovementsCount,2} сума змін: {gj.TotalDelta,4}");

    Console.WriteLine("\n=== 2. Власний метод-розширення TopBy<T> (2 звіти) ===");
    Console.WriteLine("  Топ-3 за кількістю:");
    Print(ReportService.TopByExtension(products, 3));
    Console.WriteLine("  Топ-3 найменших за кількістю:");
    Print(ReportService.LeastByExtension(products, 3));

    Console.WriteLine("\n=== 3. Синтаксис запитів (query syntax) ===");
    foreach (var g in ReportService.ByUnitQuerySyntax(products))
        Console.WriteLine($"  {g.Key,-6} позицій: {g.Count,3} сумарно: {g.TotalQuantity,6}");

    Console.WriteLine("\n=== 4. Stopwatch на 100 000 записів ===");
    var bench = ReportService.Benchmark100k();
    Console.WriteLine($"  Без проміжного ToList(): {bench.WithoutMidToListMs} мс | З проміжним ToList(): {bench.WithMidToListMs} мс (рядків: {bench.TotalLines})");
}