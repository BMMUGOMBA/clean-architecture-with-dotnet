# ADR-001: Adopt a Simple Modular Architecture

## Status

Accepted

## Context

The TransactionFeeCalculator system calculates
transaction fees using different business policies.

The current requirements do not require persistent
storage, distributed transactions, asynchronous
messaging, or independently deployed fee services.

## Decision

We will adopt a simple modular architecture.

The solution consists of:

- A core business logic library.
- A console application.
- An HTTP API.
- A unit testing project.

Fee calculation algorithms will be implemented
using the Strategy design pattern.

## Alternatives Considered

1. A tightly coupled monolithic application.
2. A modular application.
3. A distributed microservices architecture.

## Rationale

A modular application satisfies the current
business requirements while maintaining clear
separation of concerns.

It reduces unnecessary architectural and
operational complexity.

## Consequences

### Positive

- Easier development.
- Easier testing.
- Lower operational complexity.
- Improved maintainability.
- Reusable business logic.

### Negative

- No independent deployment of fee policies.
- No independent scaling of individual fee policies.

## Future Considerations

The architecture may be reconsidered if business
requirements introduce independent scaling,
deployment, or distributed processing needs.

## Principle

The Simplest Solution Ever (SSE).