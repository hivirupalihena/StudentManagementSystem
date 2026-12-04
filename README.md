# Student Management System

A console-based Student Management System developed using C# and .NET.

## Features

- Add, view, search, update and delete students.
- Add, view, search, update and delete subjects.
- Assign students to subjects.
- View student enrollments.
- Prevent duplicate student enrollments.

## Architecture

The project follows a layered architecture with separation of responsibilities.

| Project | Responsibility |
|---|---|
| Domain | Core entities and business models |
| Application | Application services and repository interfaces |
| Infrastructure | Repository implementations and data storage |
| ConsoleApp | User interface and dependency injection configuration |

## Technologies

- C#
- .NET
- Dependency Injection
- Object-Oriented Programming
- SOLID Principles

## Data Storage

The current implementation uses in-memory collections (`List<T>`) for storing data. Data is not persisted after the application closes.

## Prerequisites

- .NET SDK compatible with the project target framework.
- Git.

## Getting Started

Clone the repository:

```bash
git clone YOUR_REPOSITORY_URL
```

Navigate to the solution directory:

```bash
cd StudentManagementSystem
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project ConsoleApp
```

## Project Status

Initial implementation completed. Future improvements may include persistent database storage, input validation and additional business rules.
