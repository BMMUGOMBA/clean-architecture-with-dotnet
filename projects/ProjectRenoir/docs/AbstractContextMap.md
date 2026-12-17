# Project Renoir - Abstract Context Map

## Architectural Contexts

### Main Application

Handles presentation and application workflows.

### Domain Model

Contains business entities, rules and behaviour.

### Infrastructure

Handles persistence and external integrations.

### External Services

Provides email delivery and PDF generation.

## Context Relationships

- Main Application and Domain Model: Partnership.
- Main Application and Infrastructure: Partnership.
- Domain Model and Infrastructure: Customer/Supplier.
- Infrastructure and External Services: Conformist.

## Context Map

```mermaid
flowchart LR
    A[Main Application]
    B[Domain Model]
    C[Infrastructure]
    D[External Email Service]
    E[External PDF Service]

    A ---|Partnership| B
    A ---|Partnership| C
    B ---|Customer/Supplier| C
    C ---|Conformist| D
    C ---|Conformist| E
```

## Architectural Principles

- Protect the domain model.
- Maintain clear responsibilities.
- Minimize unnecessary dependencies.
- Isolate external implementation details.
- Avoid unnecessary distributed infrastructure.