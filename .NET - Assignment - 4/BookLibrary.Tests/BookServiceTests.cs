using BookLibrary.Core.Models;
using BookLibrary.Core.Services;
using Xunit;

namespace BookLibrary.Tests;

public class BookServiceTests
{
    [Fact]
    public void Add_AddsBookToList()
    {
        var service = new BookService();
        service.Add(new Book { Title = "Test", Author = "Author", Year = 2024 });
        Assert.Single(service.List());
    }

    [Fact]
    public void Delete_RemovesExistingBook()
    {
        var service = new BookService();
        service.Add(new Book { Title = "ToDelete", Author = "A", Year = 2020 });
        var removed = service.Delete("ToDelete");
        Assert.True(removed);
        Assert.Empty(service.List());
    }

    [Fact]
    public void Delete_ReturnsFalse_WhenBookNotFound()
    {
        var service = new BookService();
        var removed = service.Delete("Missing");
        Assert.False(removed);
    }

    [Fact]
    public void FindByTitle_IgnoresCase()
    {
        var service = new BookService();
        service.Add(new Book { Title = "Domain-Driven Design", Author = "Eric Evans", Year = 2003 });
        var found = service.FindByTitle("domain-driven design");
        Assert.NotNull(found);
        Assert.Equal("Eric Evans", found!.Author);
    }
}