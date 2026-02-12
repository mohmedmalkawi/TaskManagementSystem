# Task Management System

This project implements a Task Management System using a clean architecture approach, separating concerns into distinct layers: Domain, Application, Infrastructure, and API. This README provides an overview of the project structure, architectural patterns, and instructions for setting up, building, running, and testing the application.

## Project Structure

The solution is organized into the following projects:

- **TaskManagmentSystem.Domain**: This layer contains the core business logic, entities, value objects, enums, and domain-specific exceptions. It is independent of any external frameworks or technologies.

- **TaskManagmentSystem.Application**: This layer defines the application's use cases and orchestrates the domain entities to perform business operations. It includes interfaces for external services (e.g., repositories, email services) and DTOs for data transfer. It depends on the Domain layer.

- **TaskManagementSystem.Infrastructure**: This layer provides the implementation details for the interfaces defined in the Application layer. This includes data persistence (e.g., Entity Framework Core), external service integrations, and other infrastructure concerns. It depends on the Application layer.

- **TaskManagementSystem.API**: This is the entry point of the application, responsible for handling HTTP requests, authentication, authorization, and presenting data. It uses ASP.NET Core and depends on the Application and Infrastructure layers.

- **TaskManagementSystem.Tests**: This project contains unit and integration tests for the various layers of the application.

## Architectural Patterns

This project adheres to the principles of **Clean Architecture** and **Domain-Driven Design (DDD)**. Key aspects include:

- **Separation of Concerns**: Each layer has a specific responsibility, promoting maintainability and scalability.
- **Dependency Inversion Principle**: High-level modules do not depend on low-level modules; both depend on abstractions.
- **Domain Model**: The Domain layer encapsulates business rules and behavior, ensuring the integrity of the domain.
- **CQRS (Command Query Responsibility Segregation)**: While not fully implemented as a separate pattern, the design encourages clear separation between commands (modifying state) and queries (retrieving state).

## Getting Started

### Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0)
- A code editor (e.g., Visual Studio, VS Code)

### Setup and Build

1. **Clone the repository:**

   ```bash
   git clone <repository_url>
   cd TaskManagementSystem
   ```

2. **Restore dependencies:**

   ```bash
   dotnet restore
   ```

3. **Build the solution:**

   ```bash
   dotnet build
   ```

### Running the Application

To run the API:

1. **Navigate to the API project directory:**

   ```bash
   cd TaskManagementSystem.API
   ```

2. **Run the application:**

   ```bash
   dotnet run
   ```

   The API will typically run on `https://localhost:7000` (or a similar port). You can find the exact URL in `Properties/launchSettings.json`.

### Running Tests

To execute the unit and integration tests:

1. **Navigate to the Tests project directory:**

   ```bash
   cd TaskManagementSystem.Tests
   ```

2. **Run the tests:**

   ```bash
   dotnet test
   ```

   This will execute all tests within the `TaskManagementSystem.Tests` project and report the results.

## Further Guidance

- **Database Configuration**: Check `appsettings.json` in the `TaskManagementSystem.API` project for database connection string configurations. You might need to apply migrations if using a relational database.
- **Dependency Injection**: The `DependencyInjection.cs` files in `TaskManagementSystem.API`, `TaskManagmentSystem.Application`, and `TaskManagementSystem.Infrastructure` configure the services and repositories.
- **API Endpoints**: Refer to the `Controllers` folder in `TaskManagementSystem.API` for available API endpoints and their functionalities. Swagger/OpenAPI documentation will also be available when the API is running (e.g., `https://localhost:7000/swagger`).