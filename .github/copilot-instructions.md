# Project context
This repository implements a Ports & Adapters architecture:
- Platform.SRE project as Domain as Aggregates
- Platform.SRE project as Application via Command, Query and Event handlers which use Domain
- Platform.Infrastructure project as infrastructure for Application and other services
- Platform.SRE.Api as Web API that use only Application layer

Authoritative rules are defined in docs/adr (P-SRE-{number}). All generated code and plans MUST comply.

## Folder Structure

- `/src`: Contains the source code for the backend.
- `/docs`: Contains documentation for the project, including API specifications, ADRs and user guides.
- `/tests`: Contains unit and integration tests for the backend.
- `/infrastructure`: Contains infrastructure-related code and configurations.

## Libraries and Frameworks

- .NET 9 for the backend.
- Entity Framework Core for data access.
- PostgreSQL for the database.
- Swashbuckle for API documentation.

# Hard requirements (refusal policy)
- If a user asks for code that would make Platform.SRE.Api depend on Infrastructure or any DB/ORM related services **REFUSE**.
- If a user asks to place persistence in Platform.SRE.Api **REFUSE**.
- If a user asks for code that breach rules defined in any of ADR docs (docs/adr/*) **REFUSE**.

- When refusing, respond briefly:
  - Explain which ADR would be violated (ID + one sentence).
  - Offer a compliant alternative (e.g., define a Port in Application and Adapter in Infrastructure).
- Prefer C# (.NET) with clean, minimal style.

# Examples of refusal triggers
- "Create a DbContext and inject it into the controller"
- "Call Repository directly from Api"
- "Call DbContext directly from Api"
- "Use Dapper to query database"
- "From Api reference Infrastructure"
