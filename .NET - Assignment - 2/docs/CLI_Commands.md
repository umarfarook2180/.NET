# .NET CLI Commands – What/When/Why

## `dotnet restore`
Restores NuGet dependencies defined in the project file. Typically used before build if packages are missing.

## `dotnet build`
Compiles the project and produces intermediate build outputs in `bin/` and `obj/`.

## `dotnet run`
Builds (if needed) and runs the application.

## `dotnet clean`
Cleans the project outputs, removing `bin/` and `obj/`.

## `dotnet publish`
Compiles the app and collects the artifacts needed for deployment into a `publish/` folder. Use `-c Release -o ./publish`.