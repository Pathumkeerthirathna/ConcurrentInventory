# ConcurrentInventory

**ConcurrentInventory** is a concurrency-focused inventory management system built with **.NET 10, ASP.NET Core, Entity Framework Core, and Microsoft SQL Server**.

The project explores how to build reliable, data-consistent backend systems when multiple users or processes attempt to modify shared inventory resources concurrently.

Rather than focusing only on CRUD operations, this project demonstrates practical backend engineering concepts such as database concurrency control, transaction management, idempotency, race-condition prevention, and resilience engineering.

## Objectives

- Prevent overselling and incorrect inventory quantities.
- Maintain data integrity during concurrent operations.
- Understand and handle database race conditions.
- Implement safe inventory reservation workflows.
- Explore transaction isolation and database locking.
- Prevent duplicate operations using idempotency.
- Handle database deadlocks and transient failures.
- Improve application reliability through appropriate retry strategies.
- Investigate performance optimization and load testing.

## Technology Stack

| Technology | Purpose |
|---|---|
| .NET 10 | Backend development platform |
| ASP.NET Core Web API | REST API development |
| C# | Application programming language |
| Entity Framework Core | Object-relational mapping |
| Microsoft SQL Server | Relational database |
| xUnit | Automated testing |
| Git & GitHub | Version control and source management |

## Architecture

The solution follows a layered architecture inspired by Domain-Driven Design (DDD).

```text
ConcurrentInventory
│
├── src
│   ├── ConcurrentInventory.Api
│   ├── ConcurrentInventory.Application
│   ├── ConcurrentInventory.Domain
│   └── ConcurrentInventory.Infrastructure
│
├── tests
│   ├── ConcurrentInventory.UnitTests
│   └── ConcurrentInventory.IntegrationTests
│
├── docs
│   ├── architecture
│   ├── engineering
│   ├── performance
│   └── images
│
└── ConcurrentInventory.sln
```

### Architectural Responsibilities

- **API:** Exposes HTTP endpoints and handles incoming requests.
- **Application:** Coordinates use cases and application workflows.
- **Domain:** Contains business entities, value objects, and domain rules.
- **Infrastructure:** Handles database access and external technical concerns.
- **Unit Tests:** Verify domain and application behaviour.
- **Integration Tests:** Verify interactions between application components and infrastructure.

## Engineering Concepts

This project explores the following production-oriented engineering concepts:

### 1. Concurrency Control
Managing simultaneous operations against shared inventory resources while maintaining consistent data.

### 2. Race Conditions
Identifying and preventing situations where concurrent operations produce incorrect results.

### 3. Database Constraints
Using database-level constraints to enforce data integrity, including uniqueness requirements.

### 4. Transaction Management
Ensuring related database operations execute consistently and safely.

### 5. Optimistic Concurrency
Exploring SQL Server `rowversion` and Entity Framework Core concurrency tokens to detect conflicting updates.

### 6. Idempotency
Preventing duplicate processing when clients retry requests or submit the same operation more than once.

### 7. Deadlock Handling
Understanding SQL Server deadlocks, reducing their occurrence, and handling deadlock-victim failures safely.

### 8. Retry Strategies
Applying controlled retries for appropriate transient database failures without introducing duplicate operations.

### 9. Performance Engineering
Exploring database indexing, query optimization, concurrent workloads, and load testing.

## Documentation

Technical documentation is maintained in the `docs/` directory.

- [System Architecture](docs/architecture/system-architecture.md)
- [Deployment Architecture](docs/architecture/deployment-architecture.md)
- [Database Architecture](docs/architecture/database-architecture.md)
- [Concurrency Control](docs/engineering/concurrency-control.md)
- [Race Conditions](docs/engineering/race-conditions.md)
- [Idempotency](docs/engineering/idempotency.md)
- [Transaction Management](docs/engineering/transaction-management.md)
- [Deadlock Handling](docs/engineering/deadlock-handling.md)
- [Retry Strategies](docs/engineering/retry-strategies.md)
- [Performance Optimization](docs/performance/performance-optimization.md)
- [Load Testing](docs/performance/load-testing.md)

## Project Status

<em>This project is under active development.</em>

The solution structure, initial domain model, persistence configuration, and engineering documentation have been established.

The implementation and verification of the concurrency-control and resilience scenarios are ongoing.

Features will be marked as completed only after implementation and appropriate testing.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio 2026 or another compatible .NET IDE
- Git

### Clone the Repository

```bash
git clone https://github.com/Pathumkeerthirathna/ConcurrentInventory.git
cd ConcurrentInventory
```

### Build the Solution

```bash
dotnet restore
dotnet build
```

### Run the API

```bash
dotnet run --project src/ConcurrentInventory.Api
```

Configure the SQL Server connection string in your local configuration before running database-dependent functionality. Do not commit production credentials or secrets.

## Learning Goals

This project is also a practical learning environment for understanding how backend systems behave under concurrent workloads and how to protect data integrity in real-world applications.

The goal is to move beyond theoretical explanations and explore these concepts through implementation, automated tests, database behaviour, and practical experiments.

## Future Improvements

- Complete inventory reservation workflows.
- Implement and verify optimistic concurrency handling.
- Add concurrent request and multi-user integration tests.
- Implement safe idempotent request processing.
- Investigate and test SQL Server deadlock scenarios.
- Introduce controlled retry and failure-handling mechanisms.
- Add performance and load-testing experiments.
- Explore containerization and deployment improvements.

---

**Built as a practical exploration of concurrency, data integrity, and resilience engineering in modern .NET applications.**
