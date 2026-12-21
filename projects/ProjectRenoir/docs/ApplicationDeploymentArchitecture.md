
# Project Renoir — Deployment Architecture

## Architectural Style

Modular Monolith

## Technology Stack

- .NET 10
- ASP.NET Core
- Blazor Interactive Server
- SignalR
- In-memory caching
- xUnit

## Deployment Unit

Renoir.App is the main executable application.

The supporting class libraries are published
with the application.

The test project is not a runtime deployment unit.

## Application Responsibilities

- Business workflow orchestration
- Permission evaluation
- Document retrieval
- Data transformation
- Configuration
- Logging
- Exception translation
- Caching
- Notification abstractions

## Environment Separation

Development:

- Demonstration data
- OpenAPI and Swagger
- Notification demonstration
- Detailed diagnostic logging

Production:

- Development demonstrations disabled
- Environment-specific configuration
- Appropriate logging configuration

## Current Limitations

- No production authentication integration
- Demonstration membership storage
- No persistent document database
- No distributed cache
- No production SignalR authorization
- No complete deployment or security validation

## Future Deployment Options

- IIS
- Linux with a reverse proxy
- Containers
- Azure App Service

Deployment decisions should be driven by
operational and business requirements.
