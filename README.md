# Race_sim

Race_sim is a small race simulation (WPF and Console editions) that renders frog racers on a track, collects race stats, and includes unit tests. This repository contains a WPF UI, a console visualizer, core model & controller logic and several test projects.

## Repository layout
- `WPF_Edition/` — WPF application that displays the race and statistics (uses `System.Drawing` bitmaps and WPF interop).
  - Entry: `WPF_Edition\App.xaml` / `WPF_Edition\App.xaml.cs`
  - Visualizer: `WPF_Edition\WPFVisualize.cs`
- `Race_sim/` — Console edition and simulation runner.
  - Entry: `Race_sim\Program.cs`
  - Console visualizer: `Race_sim\Visualize.cs`
- `Model/` — Domain models (Tracks, Section, Participants, Drivers, Equipment, data collectors).
- `Controller/` — Race engine, data eventing and state (`Controller\Data.cs`, `Controller\Race.cs`).
- `*Tests/` — NUnit test projects (unit tests for data, controllers and visualizers).
- `Track/`, `Frogs/` (assets) — image assets required by visualizers (expected at runtime).

## Prerequisites
- .NET 6 SDK
- Visual Studio 2022 (or newer) with .NET desktop workload for WPF
- Optional: Git

## Build & run

### Visual Studio
1. Open the solution in Visual Studio (`.sln`).
2. Restore NuGet packages (Visual Studio does this automatically; or right-click solution -> __Restore NuGet Packages__).
3. To run the WPF UI:
   - Set `WPF_Edition` as the startup project in __Solution Explorer__.
   - Use __Start Debugging__ (F5) or __Start Without Debugging__ (Ctrl+F5).
4. To run the console edition:
   - Set `Race_sim` as the startup project and use __Start Without Debugging__ or run with debugging.
5. Run tests via __Test Explorer__ or use the dotnet CLI (below).

Important Visual Studio setting for assets: ensure the asset files (folders `Track` and `Frogs`) are copied to the output folder at build time. Select those files in the project, set __Copy to Output Directory__ to either `Copy if newer` or `Copy always`.

### dotnet CLI
From the repository root:

- Build all projects:
  - `dotnet build`
- Run WPF (Windows host required):
  - `dotnet run --project WPF_Edition/WPF_Edition.csproj`
- Run console edition:
  - `dotnet run --project Race_sim/Race_sim.csproj`
- Run tests:
  - `dotnet test`

## Assets (images)
The visualizer code locates an assets root by walking up from the application base directory until it finds `Track` or `Frogs`. To avoid missing-asset problems:
- Keep the `Track` and `Frogs` folders next to the build output (or configure your project to copy them to the output directory).
- Or run the app from the repository root (or set working directory) so the finder finds the folders.

## Tests
This solution uses NUnit for unit tests. Run tests in Visual Studio __Test Explorer__ or with `dotnet test`. Tests include coverage for data aggregation, visualize placeholders, and race movement.

## Troubleshooting
- "Assets not found" — verify `Track` and `Frogs` directories are present in output directory or adjust __Copy to Output Directory__.
- WPF bitmap interop and `System.Drawing` usage targets Windows; ensure you run the WPF edition on Windows.
- If you see unexpected visuals, confirm the working directory and asset filenames/casing match what the code expects.

## Contributing
- Create a branch for features/fixes, open a PR against `master`.
- Keep unit tests passing and add tests for new behavior.

## License
Specify repository license (add `LICENSE` file) or contact repository owner for license details.

## Quick start
1. Clone repository
2. `dotnet build`
3. `dotnet run --project WPF_Edition/WPF_Edition.csproj` (or run via Visual Studio)
