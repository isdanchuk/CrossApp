using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Core.Events;

namespace Core.Services;

public sealed class LendingService(IBookStore store, INotificationSink? sink = null) 
{
    private readonly IBookStore _store = store ?? throw new ArgumentNullException(nameof(store));

    public event EventHandler<BookChangedEventArgs>? Changed; // 

    private void OnChanged(string copyId, BookChangeKind kind, string? readerId = null, DateTimeOffset? dueDate = null)
    {
        Changed?.Invoke(this, new BookChangedEventArgs(copyId, kind, readerId, dueDate));
        sink?.Notify($"{DateTimeOffset.Now:HH:mm:ss} {kind} {copyId}");
    }

    public BookCopy AddBook(string id, string isbn, string title, int year = 2000, string? author = null, int copies = 1)
    {
        var copy = BookCopy.Create(id, isbn, title);
        _store.Add(copy);
        OnChanged(copy.Id, BookChangeKind.BookAdded);
        return copy;
    }

    public void IssueCopy(string bookId, string readerId)
    {
        var copy = _store.GetById(bookId)
            ?? throw new InvalidOperationException($"Примірник з id={bookId} не знайдено.");

        copy.Issue();
        _store.Update(copy);

        var dueDate = DateTimeOffset.Now.AddDays(14);
        OnChanged(copy.Id, BookChangeKind.CopyIssued, readerId, dueDate);
    }

    public void ReturnCopy(string bookId, string readerId)
    {
        var copy = _store.GetById(bookId)
            ?? throw new InvalidOperationException($"Примірник з id={bookId} не знайдено.");

        copy.Return();
        _store.Update(copy);

        OnChanged(copy.Id, BookChangeKind.CopyReturned, readerId);
    }

    public IReadOnlyList<BookCopy> FindAll(Func<BookCopy, bool> predicate) =>   //           func
        _store.List().Where(predicate).ToList();

    public int ImportBooks(IEnumerable<BookDto> dtos, Action<string>? onSkipped = null)        // action
    {
        int imported = 0;
        foreach (var dto in dtos)
        {
            try
            {
                var copy = BookCopy.Create(dto.Id, dto.Isbn, dto.Title, dto.IsIssued);
                _store.Add(copy);
                OnChanged(copy.Id, BookChangeKind.BookAdded);
                imported++;
            }
            catch (Exception ex)
            {
                onSkipped?.Invoke($"Пропущено запис '{dto.Id}': {ex.Message}");
            }
        }
        return imported;
    }
}