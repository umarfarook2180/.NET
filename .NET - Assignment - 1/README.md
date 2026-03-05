# HelloDotNet – Assignment 1: Exploring the .NET Ecosystem

This repository contains a minimal .NET console application created via the CLI and customized with a personalized greeting for **Umar Farook**.

---
## How to Run
```bash
# From the HelloDotNet folder
dotnet restore   # (usually not needed for this simple project, but safe to run)
dotnet build     # builds into ./bin and ./obj
dotnet run       # executes the console app
```

You should see an output like:
```
Welcome to .NET Training, Umar Farook! 👋
```

> A sample screenshot image is included at: `screenshot-cli-output.png`.

---
## 5 Key Takeaways
1. **.NET SDK vs Runtime**: The **SDK** includes the compiler, build tools, and templates—everything you need to *build* apps. The **Runtime** is only what you need to *run* already-built apps. Use the SDK during development; the Runtime is sufficient for deployment scenarios where you don’t build. 
2. **Project scaffolding with the CLI**: `dotnet new console -n HelloDotNet` creates a ready-to-build console project with `Program.cs` and a `.csproj` that targets a framework (here, `net10.0`).
3. **SDK-style projects**: The `.csproj` is concise and convention-based. Inline XML comments explain each property for quick reference.
4. **Build vs Run**: `dotnet build` compiles source to IL and places outputs in `bin/` (and caches in `obj/`). `dotnet run` builds (if needed) and then executes the app.
5. **bin/ and obj/**: `bin/` holds build outputs (e.g., `bin/Debug/net10.0/HelloDotNet.dll`), while `obj/` stores intermediate files used by MSBuild (incremental builds, generated files, etc.).

---
## Reflection Prompts (Answers)
- **What is the difference between SDK and Runtime?**  
  The **SDK** provides compilers, templates, and tooling to create/build apps; the **Runtime** only executes compiled apps. During development you need the SDK; end users often only need the Runtime.

- **What does the `dotnet new` command do?**  
  It scaffolds a new project from a template. For example, `dotnet new console` sets up a console app with a default `Program.cs` and a `.csproj` preconfigured with sane defaults.

- **What did you learn about `.csproj`, `bin`, and `obj`?**  
  The `.csproj` is an XML file defining project metadata and build settings. `bin/` contains final build outputs per configuration/framework. `obj/` contains intermediate files that help the build system cache and orchestrate compilation steps.

- **What happens during build vs run?**  
  *Build* compiles C# to IL, resolves dependencies, and produces artifacts in `bin/`. *Run* will build if necessary and then invoke the compiled assembly via the `dotnet` host.

- **What surprised you about the app structure?**  
  How minimal it is: modern SDK-style projects rely on conventions (implicit `using` directives, top-level statements), so a working console app can be just a few lines.

---
## Notes
- Target Framework: `net10.0` (works on machines with the .NET 10 SDK/Runtime installed). You can change it (e.g., `net8.0`, `net6.0`) in `HelloDotNet.csproj` if needed.
- This app uses top-level statements—no explicit `Main` method is required.
