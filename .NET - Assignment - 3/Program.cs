using System;
using System.Linq; // Needed for .ToList()
using ContactManager.Models;
using ContactManager.Services;

Console.Title = "CLI Contact Manager";
var service = new ContactService();

while (true)
{
    ShowMenu();
    Console.Write("Select an option: ");
    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                ListContacts();
                break;
            case "2":
                AddContact();
                break;
            case "3":
                UpdateContact();
                break;
            case "4":
                DeleteContact();
                break;
            case "5":
                SearchContacts();
                break;
            case "0":
                Console.WriteLine("Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid option. Try again.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine(); // spacing between loops
}

void ShowMenu()
{
    Console.WriteLine("\n==============================");
    Console.WriteLine("        Contact Manager        ");
    Console.WriteLine("==============================");
    Console.WriteLine("1) List contacts");
    Console.WriteLine("2) Add contact");
    Console.WriteLine("3) Update contact");
    Console.WriteLine("4) Delete contact");
    Console.WriteLine("5) Search contacts");
    Console.WriteLine("0) Exit");
}

void ListContacts()
{
    var items = service.GetAll();
    if (items.Count == 0)
    {
        Console.WriteLine("No contacts yet.");
        return;
    }

    Console.WriteLine("\nID                                   | Name                 | Email                      | Phone");
    Console.WriteLine(new string('-', 100));
    foreach (var c in items)
    {
        // Adjust widths if you want other alignment
        Console.WriteLine($"{c.Id} | {c.Name,-20} | {c.Email,-25} | {c.Phone}");
    }
}

void AddContact()
{
    Console.Write("Name: ");
    var name = ReadRequired();
    Console.Write("Email: ");
    var email = ReadRequired();
    Console.Write("Phone: ");
    var phone = Console.ReadLine()?.Trim() ?? string.Empty;

    var c = new Contact
    {
        Name = name,
        Email = email,
        Phone = phone
    };

    service.Add(c);
    Console.WriteLine("Contact added.");
}

void UpdateContact()
{
    Console.Write("Enter contact ID to update: ");
    var idRaw = Console.ReadLine();
    if (!Guid.TryParse(idRaw, out var id))
    {
        Console.WriteLine("Invalid GUID.");
        return;
    }

    Console.Write("New name (leave empty to keep): ");
    var name = EmptyToNull(Console.ReadLine());
    Console.Write("New email (leave empty to keep): ");
    var email = EmptyToNull(Console.ReadLine());
    Console.Write("New phone (leave empty to keep): ");
    var phone = EmptyToNull(Console.ReadLine());

    var ok = service.Update(id, name, email, phone);
    Console.WriteLine(ok ? "Updated." : "Contact not found.");
}

void DeleteContact()
{
    Console.Write("Enter contact ID to delete: ");
    var idRaw = Console.ReadLine();
    if (!Guid.TryParse(idRaw, out var id))
    {
        Console.WriteLine("Invalid GUID.");
        return;
    }

    Console.WriteLine(service.Delete(id) ? "Deleted." : "Contact not found.");
}

void SearchContacts()
{
    Console.Write("Enter name or email: ");
    var q = Console.ReadLine() ?? string.Empty;
    var results = service.Search(q).ToList();
    if (results.Count == 0)
    {
        Console.WriteLine("No matching contacts.");
        return;
    }

    // If Contact overrides ToString() this is great; otherwise print selected fields
    foreach (var c in results)
    {
        Console.WriteLine($"{c.Id} | {c.Name} | {c.Email} | {c.Phone}");
    }
}

string ReadRequired()
{
    while (true)
    {
        var s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
        Console.Write("Value required. Try again: ");
    }
}

string? EmptyToNull(string? s)
{
    return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}