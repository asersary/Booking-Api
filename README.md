Booking API – ASP.NET Core Web API

A RESTful Booking API built with ASP.NET Core 10, Entity Framework Core, and SQL Server. The project demonstrates layered architecture, authentication and authorization, automated testing, and deployment.

Live Demo

* Deployed API: http://booking-api-dotnet.runasp.net
* Swagger UI: http://booking-api-dotnet.runasp.net/swagger

Technologies Used

* C# and .NET 10
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* ASP.NET Core Identity
* JWT Authentication and Authorization
* Dependency Injection
* Layered Architecture (Controllers and Services)
* xUnit and Moq
* EF Core InMemory and SQLite In-Memory
* WebApplicationFactory
* Git and GitHub
* Docker (fundamentals)

Features

* RESTful API endpoints for booking management.
* CRUD operations.
* User registration and login.
* Authentication and authorization using ASP.NET Core Identity and JWT.
* Protected endpoints.
* Service layer for separating business logic.
* Dependency Injection.
* Automated unit and integration testing.
* Deployed on MonsterASP.NET.

How to Test the API

You can explore and test the deployed API directly through Swagger UI without downloading or running the project locally.

1. Open Swagger UI

Visit:

http://booking-api-dotnet.runasp.net/swagger

Swagger displays the available API endpoints and allows you to send HTTP requests directly from your browser.

2. Register a New User

* Find the Register endpoint under the Auth section.
* Click Try it out.
* Enter the required registration details.
* Click Execute.

3. Login

* Find the Login endpoint.
* Click Try it out.
* Enter the credentials of the registered user.
* Click Execute.
* Copy the JWT access token returned in the response.

4. Authorize with JWT

* Click the Authorize button at the top of Swagger UI.
* Enter the JWT token in the authorization field.
* Click Authorize, then close the dialog.

5. Test Protected Endpoints

You can now test the protected Booking endpoints directly through Swagger.

Select an endpoint, click Try it out, provide the required data, and click Execute.

The JWT token will be sent with authorized requests.

Automated Testing

The project includes 12 automated tests:

* 10 Service Unit Tests using EF Core InMemory.
* 1 Controller Unit Test using Moq.
* 1 Integration Test using WebApplicationFactory and SQLite In-Memory.

All 12 tests passed successfully.

To run the tests locally:

dotnet test

Run Locally

1. Clone the repository:

git clone https://github.com/asersary/Booking-Api.git

2. Open the solution:

cd "Booking Project"

3. Configure your SQL Server connection string and JWT settings in your local configuration.
4. Apply database migrations:

dotnet ef database update --project "Booking Api/Booking Api.csproj"

5. Run the application:

dotnet run --project "Booking Api/Booking Api.csproj"

Docker

A Dockerfile and .dockerignore are included in the repository.

Build the Docker image:

docker build -t booking-api .

API Testing File

The repository also includes Booking API.http, which contains sample HTTP requests that can be executed using the REST Client extension in Visual Studio Code.

Author

Aser Ibrahim

* GitHub: https://github.com/asersary
* LinkedIn: LinkedIn Profile