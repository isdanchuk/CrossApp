namespace Core.Reports;

public sealed record LoanLine(string CopyId, string ReaderId, int DaysOverdue);

public sealed record CopyLoansSummary(string CopyId, string Title, int LoansCount, int TotalDays);

public sealed record BenchmarkSummary(long WithoutMidToListMs, long WithMidToListMs, int TotalRows);