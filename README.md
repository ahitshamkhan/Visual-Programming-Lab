# Visual Programming Lab

![C#](https://img.shields.io/badge/C%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4.svg?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4.svg?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4.svg?style=for-the-badge&logo=windows&logoColor=white)

A collection of **Visual Programming** lab exercises and assignments covering C# fundamentals, Windows Forms, database connectivity, image processing, and ASP.NET Core development.

This repository contains practical examples for learning how to build desktop applications and web APIs using Microsoft technologies. Each lab is maintained in its own folder and may have different framework and database requirements.

## Table of Contents

- [Projects and Labs](#projects-and-labs)
- [Topics Covered](#topics-covered)
- [Repository Structure](#repository-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [ASP.NET Core Web API](#aspnet-core-web-api)
- [Database Configuration](#database-configuration)
- [Academic and Security Notes](#academic-and-security-notes)

## Projects and Labs

| Project | Platform | Main Topics |
|---|---|---|
| [VP LAB 6](./VP%20LAB%206/) | Windows Forms, .NET Framework 4.7.2 | Radio buttons, combo boxes, labels, font styles and sizes, colors, image and list controls |
| [VP LAB 7](./VP%20LAB%207/) | Windows Forms, .NET Framework 4.7.2 | Menus, context menus, font families, text styles, and colors |
| [VP LAB 9 Database Connection](./VP%20Lab%209%20Database%20Connection/) | Windows Forms, ADO.NET, PostgreSQL | Database connection, student records, insert, update, delete, and refresh |
| [VP Assignment 2](./VP%20Assignment%202/) | Windows Forms, .NET 10 | Citizen registration, MySQL persistence, search/edit/delete, reports, and OpenCV image processing |
| [VP Lab 11 ASP.NET Web API](./VP%20Lab%2011%20ASP.NET%20Web%20API/) | ASP.NET Core, EF Core, PostgreSQL, .NET 10 | MVC login view, registration/login, product CRUD endpoints, password hashing, and OpenAPI |

## Topics Covered

- C# classes, methods, properties, and event-driven programming
- Windows Forms controls and user interface design
- Menus, context menus, selection controls, and dynamic text formatting
- ADO.NET and Entity Framework Core
- PostgreSQL and MySQL database connectivity
- CRUD operations
- ASP.NET Core MVC and Web API routing
- HTTP methods: `GET`, `POST`, `PUT`, `PATCH`, and `DELETE`
- Password hashing and credential verification
- Image processing with OpenCvSharp

## Repository Structure

```text
Visual-Programming-Lab/
├── VP LAB 6/                         # Windows Forms control exercises
├── VP LAB 7/                         # Menus and formatting exercises
├── VP Lab 9 Database Connection/     # ADO.NET + PostgreSQL desktop app
├── VP Assignment 2/                  # .NET 10 citizen management desktop app
│   ├── Forms/
│   ├── Models/
│   ├── Services/
│   └── UI/
└── VP Lab 11 ASP.NET Web API/        # ASP.NET Core + PostgreSQL web project
    ├── Controllers/
    ├── Data/
    ├── Models/
    └── Views/
```

## Prerequisites

### .NET Framework Windows Forms labs (6, 7, and 9)

- Windows
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.7.2 Developer Pack
- PostgreSQL for Lab 9

### Modern .NET projects

- .NET 10 SDK
- Visual Studio 2022 or Visual Studio Code
- Windows to run the Windows Forms Assignment 2 project
- PostgreSQL for Lab 11
- MySQL Server for Assignment 2

## Getting Started

The labs are independent. Open the solution or project for the lab you want to run; there is no single solution at the repository root.

### Windows Forms labs

Open one of these solution files in Visual Studio, restore packages if prompted, set the relevant project as the startup project, and press **F5**:

```text
VP LAB 6/VP Lab-6.slnx
VP LAB 7/VP LAB 7.slnx
VP Lab 9 Database Connection/VP lab 9 Database Connection.slnx
```

### Assignment 2

From PowerShell:

```powershell
cd "VP Assignment 2"
dotnet restore "NADRA_CitizenSystem.csproj"
dotnet run --project "NADRA_CitizenSystem.csproj"
```

See the [Assignment 2 README](./VP%20Assignment%202/README.md) for additional project-specific requirements and limitations.

## ASP.NET Core Web API

The Lab 11 application targets .NET 10 and requires a PostgreSQL connection string. From PowerShell:

```powershell
cd "VP Lab 11 ASP.NET Web API"
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=VP_Lab_11;Username=postgres;Password=YOUR_PASSWORD"
dotnet restore "VP lab 11 MVP WEB API.csproj"
dotnet run --project "VP lab 11 MVP WEB API.csproj"
```

The default MVC route opens the account login view. OpenAPI is mapped in the Development environment. Refer to the [Lab 11 README](./VP%20Lab%2011%20ASP.NET%20Web%20API/README.md) for details.

### API routes

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register a user |
| `POST` | `/api/auth/login` | Verify user credentials |
| `GET` | `/api/products` | Get all products |
| `GET` | `/api/products/{id}` | Get a product by ID |
| `POST` | `/api/products` | Create a product |
| `PUT` | `/api/products/{id}` | Update a product |
| `PATCH` | `/api/products/{id}` | Update selected product fields |
| `DELETE` | `/api/products/{id}` | Delete a product |

## Database Configuration

Use your own local database credentials. Do not commit passwords or production connection strings to the repository.

- **Lab 9:** Configure PostgreSQL connection settings in `VP Lab 9 Database Connection/VP lab 9 Database Connection/DbConfig.cs`.
- **Assignment 2:** Configure MySQL settings in `VP Assignment 2/Services/DatabaseService.cs` as described in its README.
- **Lab 11:** Set the `ConnectionStrings__DefaultConnection` environment variable as shown in the run instructions above. The project keeps database configuration out of `appsettings.json`.

## Academic and Security Notes

- The citizen-management application is an academic demonstration, not an official NADRA application or service. Use fictional information when testing it.
- Credentials and database configuration are environment-specific; replace local settings before running the projects.
- The Lab 11 product examples use an in-memory list, while user records use Entity Framework Core with PostgreSQL. These projects are learning exercises and should not be considered production-ready systems.
