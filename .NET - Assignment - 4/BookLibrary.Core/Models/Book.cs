namespace BookLibrary.Core.Models;

public class Book
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }

    public override string ToString() => $"{Title} by {Author}, {Year}";
}