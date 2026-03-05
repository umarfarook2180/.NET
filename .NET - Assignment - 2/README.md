# Assignment 2 – Mastering .csproj & .NET CLI Operations

This sample console app demonstrates:
- Editing `.csproj` metadata (Authors, Company, custom property with comments)
- Running core .NET CLI commands (build, run, clean, restore, publish)
- Installing and using **Newtonsoft.Json** via CLI
- Using **System.Text.Json** for comparison
- Producing JSON output files and explaining typical `./publish` contents

> **Target Framework**: `net10.0` (Update to your installed SDK if needed, e.g., `net8.0`).

## Project Structure
```
Assignment2_Mastery/
├─ Assignment2.csproj
├─ Program.cs
├─ Book.cs
├─ outputs/ (generated at runtime)
├─ docs/
│  ├─ CLI_Commands.md
│  └─ publish_directory_listing.txt
└─ README.md
```

## Quick Start
```bash
# From this folder
# 1) Restore dependencies
 dotnet restore

# 2) Build
 dotnet build -c Release

# 3) Run
 dotnet run --project ./Assignment2_Mastery.csproj

# 4) Publish (self-contained example below publishes framework-dependent by default)
 dotnet publish -c Release -o ./publish
```

### Expected Output
Running the app creates an `outputs/` folder with:
- `newtonsoft.json` – Newtonsoft.Json default (PascalCase)
- `systemtextjson_default.json` – System.Text.Json default (PascalCase)
- `systemtextjson_camelcase.json` – System.Text.Json with camelCase policy
- `all_outputs.json` – Convenience file containing all three as a JSON object

The console prints all three JSON strings too.

## NuGet Package (Newtonsoft.Json)
This project references `Newtonsoft.Json` in the `.csproj`. If you prefer the CLI flow:
```bash
# From project folder
 dotnet add package Newtonsoft.Json
```

## Notes on `dotnet publish`
Run `dotnet publish -c Release -o ./publish`. See `docs/publish_directory_listing.txt` for an explanation of typical files produced.