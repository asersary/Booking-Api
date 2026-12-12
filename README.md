Booking API

A RESTful Booking Management API built with ASP.NET Core 10, Entity Framework Core, and SQL Server. The project provides booking management, user authentication, and role-based authorization.

Features

* CRUD operations for managing bookings.
* Layered Architecture with Controllers and Services.
* Entity Framework Core for database operations.
* SQL Server database integration.
* User registration and login using ASP.NET Core Identity.
* JWT-based Authentication and Authorization.
* Role-based access control.
* Unit Testing and Integration Testing.

Technologies Used

* C# / .NET 10
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* ASP.NET Core Identity
* JWT (JSON Web Tokens)
* xUnit
* Moq
* EF Core InMemory and SQLite
* Docker
* Git & GitHub

Testing

The project includes 12 automated tests:

* 10 Service Unit Tests using EF Core InMemory.
* 1 Controller Unit Test using Moq.
* 1 Integration Test using WebApplicationFactory and SQLite in-memory.

All 12 tests passed successfully.

Docker

The project includes a Dockerfile and .dockerignore for building a Docker image.

To build the image:

docker build -t booking-api .

Deployment

The API is deployed on MonsterASP.NET.

Base URL:

http://booking-api-dotnet.runasp.net

The deployed API was tested successfully, including:

* User Registration.
* User Login.
* JWT Authentication.
* Access to protected endpoints.

API Testing

You can find sample HTTP requests in:

Booking API.http

These requests can be executed using the REST Client extension in Visual Studio Code.

Getting Started

1. Clone the repository:

git clone https://github.com/asersary/Booking-Api.git

2. Open the solution:

Booking Api.sln

3. Configure your database connection string and JWT settings using .NET User Secrets or environment variables.
4. Apply database migrations:

dotnet ef database update --project "Booking Api/Booking Api.csproj"

5. Run the API:

dotnet run --project "Booking Api/Booking Api.csproj"

Author

GitHub: https://github.com/asersary
