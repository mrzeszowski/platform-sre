# P-SRE-003: Application Services Through Handlers Only

## Status
Accepted

## Date
2025-10-04

## Context

The Platform SRE microservice implements a CQRS (Command Query Responsibility Segregation) pattern with event-driven architecture to maintain clear separation of concerns and ensure consistent application logic execution. The current implementation provides three types of handlers through the `Platform.Infrastructure.Abstractions` package:

- `ICommandHandler<TCommand>` for handling write operations and business commands
- `IQueryHandler<TQuery, TResponse>` for handling read operations and data queries  
- `IEventHandler<TEvent>` for handling domain events and cross-cutting concerns

As evidenced by the existing implementation in `OpenErrorBudgetWindowHandler`, command handlers serve as application services that orchestrate domain operations, coordinate with repositories, and manage transaction boundaries. However, without explicit architectural constraints, developers might be tempted to:

- Implement application logic directly in controllers or API endpoints
- Create custom "service" classes that bypass the handler pattern
- Scatter business logic across multiple layers without clear boundaries
- Implement application workflows outside the established handler infrastructure
- Mix application logic with presentation logic in controllers
- Create ad-hoc application services that don't follow the established patterns

This inconsistency could lead to:
- Violation of single responsibility principle and separation of concerns
- Difficulty in testing application logic in isolation
- Inconsistent error handling and cross-cutting concerns implementation
- Challenges in implementing features like auditing, logging, and monitoring
- Loss of benefits from the CQRS pattern and clear read/write separation
- Scattered application logic that becomes difficult to maintain and evolve
- Inconsistent transaction management and data consistency handling

## Decision

**All application services and business logic within the Platform SRE microservice MUST be implemented exclusively through Command Handlers, Query Handlers, and Event Handlers. Any other method of implementing application logic is strictly forbidden.**

This decision encompasses the following constraints:

1. **Handler Pattern Enforcement**: All application logic must be encapsulated within handlers implementing the appropriate interface (`ICommandHandler<T>`, `IQueryHandler<T,R>`, or `IEventHandler<T>`)
2. **No Custom Service Classes**: Creating custom "service" classes, "business logic" classes, or "application service" classes outside the handler pattern is prohibited
3. **Controller Isolation**: Controllers and API endpoints must only coordinate with handlers and not contain business logic
4. **Single Responsibility**: Each handler must handle exactly one command, query, or event type
5. **Consistent Structure**: All handlers must follow the established pattern of dependency injection and async/await operations

### Approved Application Service Implementation Methods:
- `ICommandHandler<TCommand>` implementations for write operations, business commands, and state changes
- `IQueryHandler<TQuery, TResponse>` implementations for read operations, data retrieval, and reporting
- `IEventHandler<TEvent>` implementations for domain event processing and cross-cutting concerns
- Dependency injection of repositories, domain services, and infrastructure components into handlers
- Coordination between handlers through event publishing and domain event handling

### Strictly Forbidden:
- Custom service classes (e.g., `ErrorBudgetService`, `ApplicationService`, etc.)
- Business logic implementation directly in controllers or API endpoints
- Application logic scattered across multiple non-handler classes
- Direct instantiation of handlers or bypassing the handler infrastructure
- Mixing application logic with presentation logic
- Creating application workflows outside the handler pattern

### Handler Responsibilities:
- **Command Handlers**: Execute business operations, coordinate with aggregates through repositories, manage transactions, publish domain events
- **Query Handlers**: Retrieve and transform data for presentation, implement read-side logic, optimize queries for specific use cases
- **Event Handlers**: Process domain events, implement cross-cutting concerns, coordinate between bounded contexts

### Benefits of This Approach:
- **Clear Separation of Concerns**: Each handler has a single, well-defined responsibility
- **Testability**: Handlers can be easily unit tested in isolation with mocked dependencies
- **Consistency**: Uniform approach to implementing application logic across the entire microservice
- **CQRS Benefits**: Clear separation between read and write operations with optimized handlers
- **Cross-Cutting Concerns**: Consistent implementation of logging, auditing, and monitoring through handler infrastructure
- **Maintainability**: Application logic is centralized and follows predictable patterns
- **Scalability**: Handlers can be independently optimized and scaled based on their specific requirements

### Implementation Guidelines:
- Handlers should be stateless and rely on dependency injection for their dependencies
- Each handler should handle exactly one command, query, or event type
- Handlers should coordinate with domain aggregates through the repository pattern (as per P-SRE-002)
- Handlers should use EF Core for data access through repositories (as per P-SRE-001)
- Cross-cutting concerns should be implemented through event handlers rather than scattered across command/query handlers
- Transaction management should be handled at the handler level, typically through the AppContext.SaveChangesAsync() pattern

### Exceptions:
- Infrastructure concerns (logging, monitoring, health checks) may be implemented outside handlers but should not contain business logic
- Configuration and startup logic in Program.cs and dependency injection setup
- Data validation at the presentation layer (controllers) for basic request validation, but business rule validation must remain in handlers
- Integration test helpers and test utilities for testing purposes

## Consequences

### Positive:
- Consistent application logic implementation across the entire microservice
- Clear boundaries between presentation, application, and domain layers
- Enhanced testability through isolated, dependency-injected handlers
- Better adherence to CQRS principles and event-driven architecture
- Simplified debugging and troubleshooting with predictable execution paths
- Improved maintainability through standardized patterns
- Better support for cross-cutting concerns through event handling

### Negative:
- Potential overhead of creating handlers for simple operations
- Learning curve for developers unfamiliar with the handler pattern
- Additional abstractions that may seem unnecessary for trivial operations
- Dependency on the handler infrastructure and its proper configuration

### Mitigation:
- Provide clear guidelines and examples for handler implementation
- Create templates and code generation tools to reduce boilerplate
- Ensure proper documentation and training for the development team
- Regular code reviews to enforce the architectural constraints
- Tooling and linting rules to detect violations of the handler pattern

## Related Decisions:
- P-SRE-001: Data Access Through EF Core Only
- P-SRE-002: Aggregate Access Through IRepository<> Only

This decision builds upon the previous ADRs to create a complete architectural framework where handlers serve as application services, repositories manage aggregate access, and EF Core handles all data access operations.