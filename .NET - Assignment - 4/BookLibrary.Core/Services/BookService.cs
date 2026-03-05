using System.Collections.Concurrent;
using BookLibrary.Core.Models;

namespace BookLibrary.Core.Services;

public class BookService : IBookService
{
    // Thread-safe collection to allow future extension (not required but safe)
    private readonly ConcurrentDictionary<string, Book> _books = new(StringComparer.OrdinalIgnoreCase);

    public void Add(Book book)
    {
        if (book is null) throw new ArgumentNullException(nameof(book));
        if (string.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Title is required", nameof(book));
        if (string.IsNullOrWhiteSpace(book.Author)) throw new ArgumentException("Author is required", nameof(book));
        _books[book.Title.Trim()] = book;
    }

    public bool Delete(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return false;
        return _books.TryRemove(title.Trim(), out _);
    }

    public Book? FindByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return null;
        return _books.TryGetValue(title.Trim(), out var book) ? book : null;
    }

    public IReadOnlyList<Book> List() => _books.Values.OrderBy(b => b.Title).ToList();
}