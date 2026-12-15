# AGENTS.md

Instructions for any AI coding agent or human working in this repository. This file is self-contained.

## What this is

JV API is a .NET 10 Web API boilerplate: Minimal APIs, vertical-slice CQRS handlers, FluentValidation, EF Core, JWT auth, Serilog and Docker. This is the project-starter branch. It ships without the Products/Categories sample and without tracked EF Core migrations. The main branch keeps the full reference feature.

## Architecture

```
Domain <- Application <- WebApi
          ^              |
          +-- Infrastructure
```

| Project | Contents |
| --- | --- |
| src/Domain | Entities User, Role, UserRole and RefreshToken; EntityBase; service ports IJwtService, IEmailService, IFileStorageService, ICurrentUserService and ILogCleanupService; option types JwtOptions, SmtpOptions, FileStorageOptions and LogCleanupOptions. No external dependencies. |
| src/Application | CQRS use cases under Features/Area/UseCase, IAppDbContext, ValidationBehavior, shared DTOs and application exceptions. Depends only on Domain. |
| src/Infrastructure | AppDbContext, EF entity configurations, seed data, audit and soft-delete interceptors, concrete services, DI wiring AddInfrastructure and InitializeDatabaseAsync. No tracked migrations in this branch. |
| src/WebApi | Composition root: Program.cs, Minimal API endpoints, route/name/tag constants, exception middleware, Swagger, CORS and rate limiting. Only project allowed to reference Infrastructure directly. |
| src/Tests | Single xUnit project with folder per area, EF Core InMemory and hand-written fakes FakeJwtService and FakeCurrentUserService in TestBase.cs. No mocking library is used. |

src/Shared does not exist. Do not recreate it without a concrete reason.

## Adding a new feature

This branch has no Products slice. Use the Auth use cases (Login, Register, Refresh, Revoke, Me) as the style reference. To add a new use case, follow this order.

| Order | File or step |
| --- | --- |
| 1 | Add the entity under src/Domain/Entities, extending EntityBase. |
| 2 | Add an IEntityTypeConfiguration under src/Infrastructure/Persistence/Configurations with the foreign key and HasQueryFilter(x => !x.Deleted). |
| 3 | Add the DbSet property to both Infrastructure/Persistence/AppDbContext.cs and Application/Abstractions/Persistence/IAppDbContext.cs. Handlers only see the interface. |
| 4 | Add the request DTO and response DTO under Application/Features/Area/UseCase. |
| 5 | Add the command or query record. Commands implement ICommand TResponse or ICommand when there is no response. Queries implement IQuery TResponse. |
| 6 | Add the validator with AbstractValidator TCommand for commands that carry a body. |
| 7 | Add the handler implementing ICommandHandler or IQueryHandler. Return ValueTask TResponse, use IAppDbContext and Mapster Adapt or ProjectToType. Never inject the concrete AppDbContext. |
| 8 | Add route constants under src/WebApi/Constants using ApiGroups, EndpointNames, EndpointDescriptions and EndpointTags. |
| 9 | Add an abstract endpoint base under src/WebApi/Endpoints/Abstractions that fixes Group and Tag. |
| 10 | Add the concrete IEndpoint under src/WebApi/Endpoints/Area. Map the route, build the message, send it through IMediator and call RequireAuthorization or AllowAnonymous. |
| 11 | Add the test under src/Tests/Area following the test pattern below. |
| 12 | Optionally add an .rest file under http/Area for manual smoke testing. |

No manual handler registration exists. Mediator handlers are registered by the source generator and validators and endpoints are discovered by assembly reflection. WebApi/Extensions/ApiServicesExtensions.cs calls AddMediator with the Application assembly and AddValidatorsFromAssembly. WebApi/Endpoints/EndpointRegistration.cs and WebApi/Extensions/EndpointExtensions.cs scan for IEndpoint implementations, so a new endpoint class needs no Program.cs change.

## Conventions

| Topic | Convention |
| --- | --- |
| Naming | File name matches class name. Suffixes are Command, Query, Handler, Request, Response, Validator and Endpoint. |
| Messaging | Commands implement ICommand TResponse, or ICommand when there is no response. Queries implement IQuery TResponse. Handlers return ValueTask TResponse. Use IMediator. Application references Mediator.Abstractions. WebApi references Mediator.SourceGenerator with PrivateAssets all and calls AddMediator with ServiceLifetime.Scoped and ValidationBehavior as pipeline behavior. |
| Validators | Required for commands that carry a body. Parameterless queries and ID-only deletes do not need one. |
| Response DTOs | Command-specific responses are narrow. Shared response DTOs can carry Sieve filter and sort attributes. |
| Persistence style | No Repository, no Unit of Work, no AutoMapper and no ASP.NET Identity. Handlers use IAppDbContext directly, mapping uses Mapster and auth uses custom sec.Users, sec.Roles, sec.UserRoles and sec.RefreshTokens tables with PasswordHasher T. |
| Auth seam | Use RequireAuthorization or AllowAnonymous on the endpoint route builder. No role or policy authorization exists yet. |
| Timestamps | Persisted timestamps use DateTimeOffset, not DateTime. Use DateTimeOffset.UtcNow. Only convert to DateTime at framework boundaries such as SecurityTokenDescriptor.Expires. The Serilog audit.Logs table is owned by the MSSQL sink and keeps DateTime. |

## Test pattern

Instantiate the real handler directly against TestBase EF InMemory AppDbContext and use FakeJwtService and FakeCurrentUserService for external dependencies. Call the handler and assert on both the response and the database state. Do not duplicate coverage by re-implementing assertions against the DbContext outside the handler.

## Commands

dotnet restore WebApi.slnx

dotnet build WebApi.slnx

dotnet test src/Tests/Tests.csproj

dotnet run --project src/WebApi/WebApi.csproj

The repository has no tracked migrations on this branch. Create the first migration for a new project with dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/WebApi and apply it with dotnet ef database update --project src/Infrastructure --startup-project src/WebApi.

## Production hardening checklist

Before using this as a real public API, replace seed credentials, define authorization policies and roles, decide whether public registration stays enabled, set real CORS origins and JWT secret, move secrets to a secret manager, review refresh-token storage and revocation, add persistent file storage if local disk is not enough, review log retention and add integration tests around HTTP endpoints.
