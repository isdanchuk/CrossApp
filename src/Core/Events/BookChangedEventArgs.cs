namespace Core.Events;

public sealed class BookChangedEventArgs( //
    string copyId,
    BookChangeKind kind,
    string? readerId = null,
    DateTimeOffset? dueDate = null) : EventArgs
{
    public string CopyId { get; } = copyId;
    public BookChangeKind Kind { get; } = kind;
    public string? ReaderId { get; } = readerId;
    public DateTimeOffset? DueDate { get; } = dueDate;
    public DateTimeOffset At { get; } = DateTimeOffset.Now;
}