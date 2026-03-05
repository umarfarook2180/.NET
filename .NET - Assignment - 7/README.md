# Assignment 7 – MVC Routing & Dynamic Interaction (.NET 10)

Tech stack: **ASP.NET Core MVC 10**, Bootstrap 5, jQuery Unobtrusive Validation.

## Run
```bash
# inside this folder
dotnet run
# open the shown https://localhost:xxxx url
```

## Key features
- Attribute routing under `/projects` with friendly paths (list, add, details, edit, delete).
- Model binding + data annotations validation.
- GET → POST → Redirect (PRG) pattern; toasts via TempData after actions.
- Responsive UI: cards, status badges, light/dark theme toggle.

## Structure
```
MvcRoutingDynamicInteraction_net10/
  Controllers/
    HomeController.cs
    ProjectsController.cs
  Models/
    IProjectRepository.cs
    InMemoryProjectRepository.cs
    Project.cs
  Views/
    Home/Index.cshtml
    Projects/Index.cshtml
    Projects/Details.cshtml
    Projects/Create.cshtml
    Projects/Edit.cshtml
    Projects/_Form.cshtml
    Shared/_Layout.cshtml
    Shared/_Toast.cshtml
    Shared/_ValidationScriptsPartial.cshtml
    _ViewImports.cshtml
    _ViewStart.cshtml
  wwwroot/
    css/site.css
    js/site.js
  Program.cs
  MvcRoutingDynamicInteraction.csproj
  README.md
```
