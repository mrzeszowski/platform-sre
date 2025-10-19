# Platform SRE API

ASP.NET Core Web API for Site Reliability Engineering platform with Ports & Adapters architecture.

## Quick Start

1. **Start PostgreSQL database:**
   ```bash
   docker-compose up -d
   ```

2. **Run the application:**
   ```bash
   dotnet run --project src/Platform.SRE.Api
   ```

3. **Access API documentation:**
   - Swagger UI: http://localhost:5000/swagger

## Development

- **Database migrations:**
  ```bash
  dotnet ef migrations add <MigrationName> --project src/Platform.SRE
  dotnet ef database update --project src/Platform.SRE
  ```

- **Run tests:**
  ```bash
  dotnet test
  ```

## Architecture

This project follows Ports & Adapters (Hexagonal) architecture:
- **Domain**: Core business logic in `Platform.SRE`
- **Application**: Command/Query handlers in `Platform.SRE`
- **Infrastructure**: Data access and external services in `Platform.Infrastructure`
- **API**: Web interface in `Platform.SRE.Api`

See `docs/adr/` for architectural decisions.