# NADRA Citizen System — UI Stage

Academic demonstration only. This is not an official NADRA application and does not connect to any official NADRA service.

## Requirements

- Visual Studio with the .NET desktop development workload
- A Windows Forms-compatible modern .NET SDK matching the target framework in the `.csproj`

## Open

Open `NADRA_CitizenSystem.csproj` in Visual Studio, restore/build, then press F5.

## Current UI-stage functionality

- Dashboard with sample statistics
- Citizen registration form with basic validation and optional image selection
- MySQL-backed citizen registration with an in-memory dashboard list
- In-memory citizen search, edit and delete
- OpenCV image lab with grayscale, blur, edge detection, and export
- Reports summary

## Important limitations

- The initial dashboard records are demonstration data stored in memory. New registrations are saved to MySQL.
- OpenCV processing requires the bundled OpenCvSharp Windows runtime and runs locally on selected images.
- MySQL connection is tested when the application starts, and the `Citizens` table is created automatically.
- Use fictional citizen information only.
