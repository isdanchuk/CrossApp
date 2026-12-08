using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<BookCopy> Books() =>
    [
        BookCopy.Create("C-001", "978-0132350884", "Clean Code", isIssued: false),
        BookCopy.Create("C-002", "978-0132350884", "Clean Code (прим. 2)", isIssued: true),
        BookCopy.Create("C-003", "978-0201633610", "Design Patterns", isIssued: false),
        BookCopy.Create("C-004", "978-0201633610", "Design Patterns (прим. 2)", isIssued: true),
        BookCopy.Create("C-005", "978-0131103627", "The C Programming Language", isIssued: false),
        BookCopy.Create("C-006", "978-0321125217", "Domain-Driven Design", isIssued: false),
        BookCopy.Create("C-007", "978-0596007126", "Head First Design Patterns", isIssued: true),
        BookCopy.Create("C-008", "978-0134757599", "Refactoring", isIssued: false),
        BookCopy.Create("C-009", "978-0135957059", "The Pragmatic Programmer", isIssued: false),
        BookCopy.Create("C-010", "978-1449373320", "Designing Data-Intensive Apps", isIssued: true),
        BookCopy.Create("C-011", "978-0321356680", "Effective Java", isIssued: false),
        BookCopy.Create("C-012", "978-1617294532", "C# in Depth", isIssued: false),
        BookCopy.Create("C-013", "978-0134494166", "Clean Architecture", isIssued: true),
        BookCopy.Create("C-014", "978-0262033848", "Introduction to Algorithms", isIssued: false),
        BookCopy.Create("C-015", "978-1491950357", "Building Microservices", isIssued: false),
        BookCopy.Create("C-016", "978-0137081073", "The Clean Coder", isIssued: true)
    ];
}