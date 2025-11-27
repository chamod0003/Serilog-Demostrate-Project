# StudentSerilog

StudentSerilog is an ASP.NET Core Web API project built with .NET 8 for managing students, courses, and subjects. It demonstrates CRUD operations, uses Entity Framework Core for data access, and integrates Serilog for structured logging with SEQ support.

## Features
- Manage students, courses, and subjects via RESTful API endpoints
- Entity Framework Core for database access
- Serilog for structured logging
- SEQ integration for log management and visualization
- JWT authentication and ASP.NET Core Identity support
- Swagger (OpenAPI) for API documentation
- xUnit-based unit tests with EF Core In-Memory provider

## Getting Started

### Prerequisites
- .NET 8 SDK
- (Optional) SEQ server for log viewing

### Setup
1. Clone the repository:
   ```sh
   git clone <your-repo-url>
   ```
2. Navigate to the project directory:
   ```sh
   cd StudentSerilog2/StudentSerilog
   ```
3. Restore dependencies:
   ```sh
   dotnet restore
   ```
4. Update `appsettings.json` to configure your database and SEQ server URL if needed.
5. Run the application:
   ```sh
   dotnet run
   ```
6. Access Swagger UI at `https://localhost:<port>/swagger` for API documentation and testing.

### Running Tests
Navigate to the test project directory and run:
```sh
cd ../TestProject1
 dotnet test
```

## Logging with SEQ
- Logs are sent to the SEQ server as configured in `appsettings.json`.
- To view logs, run a SEQ server locally or remotely and set the `serverUrl` in the Serilog configuration.

## License
This project is for educational purposes.
