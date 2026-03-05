
# Student Course Management System (ASP.NET Core MVC)

A simple MVC web app demonstrating Students, Courses, and Enrollments with forms, lists, ViewModels, a customized layout, TempData messages, and EF Core InMemory database.

## How to Run

```bash
# Prerequisites: .NET SDK 10.x installed
cd StudentCourseApp_MVC_net10
# Restore packages and run
dotnet restore
dotnet run
```
Open https://localhost:5001 (or the URL printed in the console).

## How MVC was applied
- **Models**: `Student`, `Course`, and `Enrollment` represent domain entities and relationships.
- **Views**: Razor pages under `Views/Students` render lists (`Index`), details (`Details`), and forms (`Create`, `Edit`, `Delete`). A partial view `_CourseList` is reused.
- **Controllers**: `StudentsController` handles CRUD and uses `TempData` for success/failure messages. `CoursesController` lists reference data.

## ViewModel explanation
- `StudentFormViewModel` shapes form data: basic fields + `AllCourses` (for checkbox list) + `SelectedCourseIds` (chosen courses).
- `StudentDetailsViewModel` collects a `Student` with the enrolled `Courses` for display.

## Folder structure rationale
- `Models/` holds domain entities only (no UI logic), keeping separation of concerns.
- `ViewModels/` carries only data needed by views.
- `Controllers/` orchestrate requests, validate models, and coordinate EF Core operations.
- `Views/` grouped by controller with reusable partials under the same folder.
- `Data/` contains `AppDbContext` and a simple seeder (`DbSeeder`).

## Bonus features included
- **Edit/Delete** implemented with validation and confirmation.
- **TempData** used to show status messages in the layout.
- **EF Core InMemory** configured in `Program.cs` via `UseInMemoryDatabase("StudentCourseDb")`.

## Screenshots
See the `Screenshots/` folder: `form_submission.png`, `details_with_courses.png`, `student_list.png` (placeholder images—replace with your own after running locally).
