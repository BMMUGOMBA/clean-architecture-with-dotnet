
# Project Renoir — Technical Debt Register

## Purpose

Identify, prioritize and manage technical debt
while improving the long-term maintainability
of Project Renoir.

## Technical Debt Register

| ID     | Description                                             | Priority | Status             |
| ------ | ------------------------------------------------------- | -------- | ------------------ |
| TD-001 | Reported SQLite dependency vulnerability                | High     | Open               |
| TD-002 | Demo product catalogue implementation                   | Medium   | Open               |
| TD-003 | Demo product membership storage                         | High     | Open               |
| TD-004 | Production authentication and authorization integration | High     | Needs review       |
| TD-005 | HTTPS configuration                                     | Medium   | Needs review       |
| TD-006 | Synchronous persistence operations                      | Medium   | Needs review       |
| TD-007 | API integration test coverage                           | Medium   | Needs review       |
| TD-008 | Unused template classes                                 | Low      | Needs review       |
| TD-009 | Deployment configuration and secrets management         | High     | Needs review       |
| TD-010 | Architecture and API documentation                      | Medium   | Needs review<br /> |
| TD-011 | Application Layer depends on Infrastructure and Persistence | High | Open |



Technical Credit

- Clean Architecture project structure.
- Domain-driven design.
- Dependency injection.
- Repository abstractions.
- Automated xUnit tests.
- Domain events.
- Configurable application services.
- Structured logging.
- Caching.
- Modular application features.
- REST API integration.
- JavaScript module separation.
- Blazor presentation components.
- Git version control.

## Debt Management Policy

1. Identify technical debt.
2. Gather supporting evidence.
3. Evaluate its impact.
4. Assign a priority.
5. Implement incremental improvements.
6. Verify changes using automated tests.
7. Record the resolution.

## Technical Credit Improvements

### TC-001: Automated Architecture Tests

Four architecture tests protect the Domain and
Application layers against prohibited dependencies.

Benefits:

- Prevents architectural regressions.
- Enforces project dependency boundaries.
- Identifies unnecessary project references.
- Improves long-term maintainability.
- Provides automated architecture verification.

Related technical debt: TD-011.
