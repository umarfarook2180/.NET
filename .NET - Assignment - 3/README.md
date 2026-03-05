# CLI Contact Manager (Assignment 3)

A simple, modular .NET **console** app that manages contacts with **CRUD** operations and **JSON file persistence**.

## How to Run via CLI

```bash
# 1) Navigate to the project folder
cd ContactManager

# 2) Restore packages (Newtonsoft.Json)
dotnet restore

# 3) Build
dotnet build -c Release

# 4) Run
dotnet run --project ContactManager.csproj
```

> **Note:** Targets **.NET 10** (`net10.0`). Ensure your SDK is installed: `dotnet --version` should output 10.x.

## How / Where Data Is Stored
- Contacts are saved to a local JSON file: **`contacts.json`** in the app's output/base directory (same folder as the executable at runtime).
- The service loads this file on startup and writes to it after **add/update/delete** operations.

## Features
- List, Add, Update, Delete, and Search contacts (by name/email).
- Duplicate email protection.
- Clean folder structure: `Models/`, `Services/`, and `Program.cs`.

## .NET CLI Commands Used (Examples)
```bash
# create console app
dotnet new console -n ContactManager

# (optional) create solution and add project
dotnet new sln -n ContactManagerSolution
dotnet sln add ContactManager/ContactManager.csproj

# add JSON library
dotnet add ContactManager package Newtonsoft.Json

# build & run
dotnet build
dotnet run --project ContactManager/ContactManager.csproj
```

## Project Structure
```
ContactManager/
├─ ContactManager.csproj
├─ Program.cs
├─ Models/
│  └─ Contact.cs
├─ Services/
│  └─ ContactService.cs
└─ contacts.json
```

## Sample Usage
```
==============================
        Contact Manager        
==============================
1) List contacts
2) Add contact
3) Update contact
4) Delete contact
5) Search contacts
0) Exit
Select an option: 1
ID                                   | Name                 | Email                      | Phone
----------------------------------------------------------------------------------------------------
11111111-1111-1111-1111-111111111111 | Alice Johnson        | alice.johnson@example.com  | +91-98765-43210
22222222-2222-2222-2222-222222222222 | Bob Singh            | bob.singh@example.com      | +91-91234-56789
```

## Notes
- JSON persistence uses **Newtonsoft.Json** via `PackageReference` in the `.csproj`.
- You can optionally extend with logging (e.g., Serilog) if required.