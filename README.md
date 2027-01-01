# Student Management System

A full-stack Student Management System developed using **C#, .NET 10, ASP.NET Core Web API, Angular, and Microsoft SQL Server**.

The system provides student and subject management, enrollment functionality, and secure authentication using Microsoft Entra ID.

## Features

### Student Management
- Add new students.
- View all students.
- Search and retrieve students by ID.
- Update student information.
- Delete students.
- Automatically calculate student age from date of birth.

### Subject Management
- Add new subjects.
- View all subjects.
- Retrieve subjects by ID.
- Update subject information.
- Delete subjects.

### Enrollment Management
- Assign students to subjects.
- Unassign students from subjects.
- View subjects assigned to a particular student.
- Prevent duplicate student enrollments.
- Validate student and subject existence before enrollment.

### Authentication and API Security
- Microsoft Entra ID authentication.
- Secure API endpoints using JWT bearer token authentication.
- Delegated API permissions using the `access_as_user` scope.
- Protected Angular routes.
- Automatic access-token handling for authenticated API requests.

### Web Interface
- Angular-based frontend.
- Responsive application layout.
- Student management interface.
- Subject management interface.
- Enrollment management interface.
- Microsoft sign-in and sign-out functionality.

### Console Application
- Console-based interface for managing students, subjects, and enrollments.
- Menu-driven navigation.
- Reuses the Application and Infrastructure layers.

## Architecture

The backend follows **Clean Architecture principles**, ensuring separation of concerns and maintainability.

The solution consists of the following projects:

| Project | Responsibility |
|---|---|
| StudentManagement.Domain | Core entities and business models |
| StudentManagement.Application | Application services, business operations, and repository interfaces |
| StudentManagement.Infrastructure | Entity Framework Core, database context, and repository implementations |
| StudentManagement.API | RESTful API endpoints, authentication, and authorization |
| StudentManagement.Console | Console-based user interface and application configuration |
| StudentManagement.Angular | Angular frontend application |

### Backend Architecture

- Dependency Injection for managing application dependencies.
- Repository Pattern for data access abstraction.
- Separation of business logic from infrastructure concerns.
- Entity Framework Core Code First approach.
- Database migrations for schema management.

### Frontend Architecture

The Angular application follows a feature-based structure, separating functionality into:

- Students
- Subjects
- Enrollments
- Authentication
- Shared components
- Application layouts

## Technologies

### Backend
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- Microsoft SQL Server
- Dependency Injection
- Repository Pattern
- Clean Architecture
- JWT Bearer Authentication
- Microsoft Identity Web

### Frontend
- Angular
- TypeScript
- HTML
- CSS
- Angular Router
- Angular HTTP Client
- Microsoft Authentication Library (MSAL)

### Tools
- Visual Studio 2022
- Visual Studio Code
- SQL Server LocalDB
- Git
- GitHub

## Database

The application uses **Microsoft SQL Server LocalDB** for persistent data storage.

Entity Framework Core Code First is used to define and manage the database schema.

### Main Entities

- **Student:** Stores student information, including name, date of birth, and address.
- **Subject:** Stores subject information.
- **StudentSubject:** Represents the many-to-many relationship between students and subjects, including enrollment dates.

The database schema is managed through Entity Framework Core migrations.

## Getting Started

### Prerequisites

Ensure the following are installed:

- .NET 10 SDK
- Node.js and npm
- Angular CLI
- SQL Server LocalDB
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/hivirupalihena/StudentManagementSystem.git
```

Navigate to the solution directory:

```bash
cd StudentManagementSystem
```

### 2. Configure the Backend

Configure the SQL Server LocalDB connection string in the backend configuration:

```json
{
  "ConnectionStrings": {
    "StudentManagementDb": "Server=(localdb)\\MSSQLLocalDB;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Configure the Microsoft Entra ID settings for the API using your own application registration details.

Do not commit credentials, secrets, or sensitive configuration values to the repository.

### 3. Apply Database Migrations

Restore the backend dependencies:

```bash
dotnet restore
```

Apply the existing Entity Framework Core migrations:

```bash
dotnet ef database update --project StudentManagement.Infrastructure --startup-project StudentManagement.API
```

### 4. Run the Backend API

```bash
dotnet run --project StudentManagement.API
```

The API will start using its configured launch settings.

### 5. Configure and Run the Angular Frontend

Navigate to the Angular project:

```bash
cd StudentManagement.Angular
```

Install the dependencies:

```bash
npm install
```

Configure the Microsoft Entra ID application details and API scope in the frontend authentication configuration.

Start the Angular development server:

```bash
npx ng serve
```

The frontend is typically available at:

```text
http://localhost:4200
```

Ensure the backend API is running before using the application.

### 6. Run the Console Application

From the solution root:

```bash
dotnet run --project StudentManagement.Console
```

## API Endpoints

The REST API exposes the following operations:

### Students

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Student` | Retrieve all students |
| GET | `/api/Student/{id}` | Retrieve a student |
| POST | `/api/Student` | Create a student |
| PUT | `/api/Student/{id}` | Update a student |
| DELETE | `/api/Student/{id}` | Delete a student |

### Subjects

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Subject` | Retrieve all subjects |
| GET | `/api/Subject/{id}` | Retrieve a subject |
| POST | `/api/Subject` | Create a subject |
| PUT | `/api/Subject/{id}` | Update a subject |
| DELETE | `/api/Subject/{id}` | Delete a subject |

### Enrollments

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/students/{studentId}/subjects` | Retrieve a student's enrollments |
| POST | `/api/students/{studentId}/subjects/{subjectId}` | Assign a student to a subject |
| DELETE | `/api/students/{studentId}/subjects/{subjectId}` | Remove a student from a subject |

All API endpoints are protected using Microsoft Entra ID authentication and the configured delegated API scope.

## Project Status

The core implementation is completed.

The system includes a layered .NET backend, persistent database integration, secured REST API, Angular frontend, and a console-based interface.

Further improvements may include enhanced validation, automated testing, reporting functionality, and additional administrative features.
