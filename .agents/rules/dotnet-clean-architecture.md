---
trigger: always_on
description: Enforce .NET Clean Architecture folder structure, CQRS conventions, and inward dependency rules.
---

# .NET Clean Architecture Standard

Follow this exact solution layout, layer responsibility, and dependency direction for all backend development.

## 1. Solution & Folder Structure

```text
<SolutionName>/
├── src/
│   ├── Domain/
│   │   ├── Entities/             # Core business entities (e.g., Product.cs)
│   │   └── Enums/                # Domain enumerations
│   ├── Application/
│   │   ├── Common/
│   │   │   └── Behaviors/        # MediatR pipeline behaviors (Validation, Logging)
│   │   ├── Interfaces/           # Abstractions (IApplicationDbContext, IEmailService, IJwtTokenService)
│   │   ├── <Feature>/            # Feature-grouped vertical slices (e.g., Products/, Authentication/)
│   │   │   ├── Commands/
│   │   │   │   └── <Action>/     # e.g., CreateProduct/
│   │   │   │       ├── <Action>Command.cs
│   │   │   │       ├── <Action>Handler.cs
│   │   │   │       └── <Action>Validator.cs
│   │   │   └── Queries/
│   │   │       └── <QueryName>/  # e.g., GetProducts/, GetProductById/
│   │   │           ├── <QueryName>Query.cs
│   │   │           └── <QueryName>Handler.cs
│   │   └── DependencyInjection.cs
│   ├── Infrastructure/
│   │   ├── Identity/             # Authentication/JWT implementations (e.g., JwtTokenService.cs)
│   │   ├── Services/             # External integrations (e.g., EmailService.cs)
│   │   └── DependencyInjection.cs
│   ├── Persistence/
│   │   ├── ApplicationDbContext.cs
│   │   ├── Configurations/       # EF Core IEntityTypeConfiguration<T> classes
│   │   ├── Migrations/           # EF Core migrations
│   │   └── DependencyInjection.cs
│   └── Presentation/
│       └── <SolutionName>.API/
│           ├── Controllers/      # Thin HTTP controllers (e.g., ProductsController.cs, AuthController.cs)
│           ├── Middleware/       # Exception handling and custom middleware
│           ├── Extensions/       # Service registration and startup extensions
│           ├── Filters/          # Action/exception filters
│           ├── Program.cs
│           └── appsettings.json
└── <SolutionName>.sln
```

## 2. Layer Responsibilities & Dependency Direction

Enforce strict inward-only project references. Inner layers must never depend on outer layers:

- **Domain:** Contains core business entities and domain logic. **Zero project dependencies** and zero external infrastructure framework dependencies.
- **Application:** Contains business operations, CQRS commands/queries, handlers, FluentValidation validators, DTOs, and service interfaces. **References `Domain` only.**
- **Infrastructure:** Contains implementations of external technical services (JWT, email, storage, third-party APIs). **References `Application` (and `Domain` where needed).**
- **Persistence:** Contains `ApplicationDbContext`, EF Core entity configurations, and migrations. **References `Application` and `Domain`.**
- **API (Presentation):** Contains HTTP endpoints, middleware, filters, and startup configuration. **References `Application`, `Infrastructure`, and `Persistence` solely for dependency injection and startup.**

## 3. Coding Guidelines

1. **Keep controllers thin:** Controllers must only handle HTTP request/response mapping and delegate all operations to MediatR (`ISender`). Never inject `ApplicationDbContext` or repositories directly into controllers.
2. **Follow feature-based organization:** Group related commands, queries, handlers, validators, and DTOs together under `Application/<Feature>/` rather than grouping globally by technical type.
3. **Separate responsibilities:** Keep every Command, Query, Handler, and Validator in its own dedicated `.cs` file.
4. **Use DTOs strictly:** Never expose `Domain` entities or database models directly in API responses or request contracts; always map to dedicated DTOs.
5. **Modular Dependency Injection:** Each layer (`Application`, `Infrastructure`, `Persistence`) must expose its own `DependencyInjection.cs` extension method (`AddApplication()`, `AddInfrastructure()`, `AddPersistence()`) invoked cleanly inside `Program.cs`.
