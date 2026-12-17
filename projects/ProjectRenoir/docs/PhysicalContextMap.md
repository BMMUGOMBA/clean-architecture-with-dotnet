# Project Renoir - Physical Context Map

## Architecture

Modular monolith using a layered architecture.

## Project Dependencies

```mermaid
flowchart TD
    App[Renoir.App]
    Application[Renoir.Application]
    Domain[Renoir.Domain]
    Infrastructure[Renoir.Infrastructure]
    Persistence[Renoir.Persistence]

    App --> Application
    Application --> Domain
    Application --> Infrastructure
    Application --> Persistence
    Infrastructure --> Persistence
    Persistence --> Domain
```

## Supporting Libraries

- Renoir.Resources: Localizable application text.
- Renoir.Shared: Reusable utilities and extensions.

Supporting libraries are referenced when needed.

## Architectural Constraints

- Business entities belong in the domain layer.
- HTTP-specific logic belongs in the presentation layer.
- Database implementation details belong in persistence.
- External service connectors belong in infrastructure.
- Circular project dependencies are prohibited.
- The application is deployed as a modular monolith.

## Reference

Clean Architecture with .NET
Dino Esposito, Chapter 4, pages 71-74.