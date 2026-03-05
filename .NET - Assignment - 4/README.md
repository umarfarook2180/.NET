# BookLibrary (Assignment 4)

Modular CLI architecture with Serilog logging and xUnit unit tests.

## Projects

- **BookLibrary.Core** — Core domain & services (no UI).
- **BookLibrary.App** — Console UI that uses the core.
- **BookLibrary.Tests** — xUnit tests for core logic.

## Requirements satisfied

- Multi-project solution with clean separation ✔️
- Serilog file logging to `app.log` ✔️
- At least 3 passing unit tests (4 included) ✔️
- README with CLI commands, structure, sample logs, and run instructions ✔️

## CLI commands used

```bash
# Create solution and projects (reference; already included in this zip)
dotnet new sln -n BookLibrary
dotnet new classlib -n BookLibrary.Core
dotnet new console -n BookLibrary.App
dotnet new xunit -n BookLibrary.Tests

dotnet sln add BookLibrary.Core/BookLibrary.Core.csproj
dotnet sln add BookLibrary.App/BookLibrary.App.csproj
dotnet sln add BookLibrary.Tests/BookLibrary.Tests.csproj

dotnet add BookLibrary.App/BookLibrary.App.csproj reference BookLibrary.Core/BookLibrary.Core.csproj
dotnet add BookLibrary.Tests/BookLibrary.Tests.csproj reference BookLibrary.Core/BookLibrary.Core.csproj

# Add packages
# (The .csproj files already include these references. If restore fails, re-run these:)
dotnet add BookLibrary.App package Serilog --version 3.1.1
dotnet add BookLibrary.App package Serilog.Sinks.File --version 5.0.0

dotnet add BookLibrary.Tests package xunit --version 2.6.6
dotnet add BookLibrary.Tests package xunit.runner.visualstudio --version 2.5.7
```

## Folder structure

```
BookLibrary/
├─ BookLibrary.sln
├─ README.md
├─ BookLibrary.Core/
│  ├─ BookLibrary.Core.csproj
│  └─ Models/Book.cs
│  └─ Services/IBookService.cs
│  └─ Services/BookService.cs
├─ BookLibrary.App/
│  ├─ BookLibrary.App.csproj
│  ├─ Program.cs
│  └─ app.log (sample; overwritten when you run)
└─ BookLibrary.Tests/
   ├─ BookLibrary.Tests.csproj
   └─ BookServiceTests.cs
```

## Build, run, test

> **Prerequisite:** .NET SDK 10.0 or later installed.

```bash
# Restore & build the entire solution
cd BookLibrary
dotnet restore
dotnet build -c Release

# Run the console app
cd BookLibrary.App
DOTNET_ENVIRONMENT=Production dotnet run

# In another terminal, run tests from the solution root
cd ..
dotnet test --collect:"XPlat Code Coverage"
```

### Using the CLI app

```
1. Add Book
2. List Books
3. Delete Book
4. Find Book by Title
5. Exit
```

## Sample log output

> The following `app.log` is **sample/synthetic** content included for submission purposes and will be recreated/rotated by Serilog at runtime.

```
2026-02-21 08:00:00 [INF] BookLibrary started
2026-02-21 08:00:05 [INF] Book added: Clean Code by Robert C. Martin (2008)
2026-02-21 08:00:10 [INF] Listed 1 books
2026-02-21 08:00:15 [INF] Book deleted: Clean Code
2026-02-21 08:00:20 [INF] BookLibrary exiting
```

## Notes

- Projects target `net10.0` to match your SDK.
- Logging uses rolling daily files with retention of 3 files; see `Program.cs` for configuration.
- Core project includes basic validation; tests cover add/delete/find behaviors and are deterministic.
- If NuGet restore fails due to package versions, re-run the `dotnet add package` commands shown above to fetch compatible latest versions for your environment.