using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using ContactManager.Models;
using Newtonsoft.Json;

namespace ContactManager.Services;

public class ContactService
{
    private readonly string _filePath;
    private List<Contact> _contacts = new();

    public ContactService(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "contacts.json");
        LoadFromFile();
    }

    public IReadOnlyList<Contact> GetAll() => _contacts.OrderBy(c => c.Name).ToList();

    public Contact Add(Contact contact)
    {
        if (string.IsNullOrWhiteSpace(contact.Name))
            throw new ArgumentException("Name is required");
        if (string.IsNullOrWhiteSpace(contact.Email))
            throw new ArgumentException("Email is required");
        if (_contacts.Any(c => c.Email.Equals(contact.Email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("A contact with this email already exists.");

        _contacts.Add(contact);
        SaveToFile();
        return contact;
    }

    public bool Update(Guid id, string? name = null, string? email = null, string? phone = null)
    {
        var c = _contacts.FirstOrDefault(x => x.Id == id);
        if (c == null) return false;

        if (!string.IsNullOrWhiteSpace(email) && _contacts.Any(x => x.Id != id && x.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Another contact with this email already exists.");

        if (!string.IsNullOrWhiteSpace(name)) c.Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(email)) c.Email = email.Trim();
        if (!string.IsNullOrWhiteSpace(phone)) c.Phone = phone.Trim();
        SaveToFile();
        return true;
    }

    public bool Delete(Guid id)
    {
        var c = _contacts.FirstOrDefault(x => x.Id == id);
        if (c == null) return false;
        _contacts.Remove(c);
        SaveToFile();
        return true;
    }

    public IEnumerable<Contact> Search(string query)
    {
        query = query.Trim();
        return _contacts.Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                                 || c.Email.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    public void SaveToFile()
    {
        var json = JsonConvert.SerializeObject(_contacts, Formatting.Indented);
        File.WriteAllText(_filePath, json);
    }

    public void LoadFromFile()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _contacts = JsonConvert.DeserializeObject<List<Contact>>(json) ?? new List<Contact>();
        }
        else
        {
            _contacts = new List<Contact>();
        }
    }
}