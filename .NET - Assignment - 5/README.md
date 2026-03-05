
# ProjectTracker (ASP.NET Core MVC, net10.0)

A minimal MVC web app that lists software projects, shows details, and lets you add new projects. It demonstrates:

- Models, Controllers, Razor Views
- Customized shared layout with navigation
- Partial views for header & footer (BONUS)
- In-memory repository to store data during runtime (BONUS)
- Create form to add projects (BONUS)

## Prerequisites
- .NET SDK 10.x installed (`dotnet --version` should start with `10.`)

## How to Build & Run
```bash
cd ProjectTracker_net10
dotnet restore
dotnet build
dotnet run
```
Open http://localhost:5000 or https://localhost:5001 in your browser.

## CLI Commands Used
```bash
# (If starting from scratch)
dotnet new mvc -n ProjectTracker_net10

# Build & run
dotnet restore
dotnet build
dotnet run

# Publish locally
dotnet publish -c Release -o ./publish
```

After publishing, the `publish/` folder will contain the self-contained output used for local deployment/testing.

## Screenshots to Capture (for submission)
1. Projects list page (`/Projects`)
2. Project details page (`/Projects/Details/{id}`)
3. About page (`/Home/About`)
4. Explorer view of the local `publish/` folder after `dotnet publish`

## Notes
- Data is in-memory and resets on each run.
- To extend, replace the repository with EF Core + a real database.
