using BookLibrary.Core.Models;

namespace BookLibrary.Core.Services;

public interface IBookService
{
    void Add(Book book);
    IReadOnlyList<Book> List();
    bool Delete(string title);
    Book? FindByTitle(string title);
}