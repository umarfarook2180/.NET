using System;
using BookLibrary.Core.Models;
using BookLibrary.Core.Services;
using Serilog;

// Configure Serilog to write to app.log with rolling daily files
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        path: "app.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 3,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    IBookService service = new BookService();
    Log.Information("BookLibrary started");

    while (true)
    {
        Console.WriteLine("\n=== Book Library ===");
        Console.WriteLine("1. Add Book");
        Console.WriteLine("2. List Books");
        Console.WriteLine("3. Delete Book");
        Console.WriteLine("4. Find Book by Title");
        Console.WriteLine("5. Exit");
        Console.Write("Choose (1-5): ");
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Title: ");
                var title = (Console.ReadLine() ?? string.Empty).Trim();
                Console.Write("Author: ");
                var author = (Console.ReadLine() ?? string.Empty).Trim();
                Console.Write("Year: ");
                var yearText = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                {
                    Console.WriteLine("Title and Author are required.");
                    Log.Warning("Add failed: missing required fields (Title='{Title}', Author='{Author}')", title, author);
                    break;
                }

                if (!int.TryParse(yearText, out var year))
                {
                    Console.WriteLine("Invalid year.");
                    Log.Warning("Add failed: invalid year '{YearText}'", yearText);
                    break;
                }

                try
                {
                    service.Add(new Book { Title = title, Author = author, Year = year });
                    Console.WriteLine("Book added.");
                    Log.Information("Book added: {Title} by {Author} ({Year})", title, author, year);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Log.Error(ex, "Add failed for title '{Title}'", title);
                }
                break;

            case "2":
                try
                {
                    var books = service.List();
                    if (books.Count == 0)
                    {
                        Console.WriteLine("No books found.");
                    }
                    else
                    {
                        foreach (var b in books)
                        {
                            // if Book overrides ToString(), this prints nicely; otherwise format fields explicitly
                            Console.WriteLine(b);
                        }
                    }
                    Log.Information("Listed {Count} books", books.Count);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error listing books: {ex.Message}");
                    Log.Error(ex, "Listing books failed");
                }
                break;

            case "3":
                Console.Write("Enter title to delete: ");
                var delTitle = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(delTitle))
                {
                    Console.WriteLine("Title is required.");
                    Log.Warning("Delete failed: empty title");
                    break;
                }

                try
                {
                    if (service.Delete(delTitle))
                    {
                        Console.WriteLine("Deleted.");
                        Log.Information("Book deleted: {Title}", delTitle);
                    }
                    else
                    {
                        Console.WriteLine("Book not found.");
                        Log.Warning("Delete failed - not found: {Title}", delTitle);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting: {ex.Message}");
                    Log.Error(ex, "Delete failed for {Title}", delTitle);
                }
                break;

            case "4":
                Console.Write("Enter title to find: ");
                var findTitle = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(findTitle))
                {
                    Console.WriteLine("Title is required.");
                    Log.Warning("Find failed: empty title");
                    break;
                }

                try
                {
                    var found = service.FindByTitle(findTitle);
                    if (found is null)
                    {
                        Console.WriteLine("Not found.");
                        Log.Information("Find: not found for {Title}", findTitle);
                    }
                    else
                    {
                        Console.WriteLine(found);
                        Log.Information("Find: found {Title}", found.Title);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error finding: {ex.Message}");
                    Log.Error(ex, "Find failed for {Title}", findTitle);
                }
                break;

            case "5":
                Log.Information("BookLibrary exiting");
                return;

            default:
                Console.WriteLine("Please choose 1-5.");
                break;
        }
    }
}
catch (Exception ex)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.CloseAndFlush();
}