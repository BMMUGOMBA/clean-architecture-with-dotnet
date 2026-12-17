
# Application Layer Design

## Purpose

The application layer coordinates the execution
of Project Renoir's business use cases.

## Responsibilities

- Coordinate business workflows.
- Invoke domain behaviour.
- Enforce application-level access requirements.
- Coordinate persistence and external services.
- Transfer data between architectural layers.
- Return operation results.

## Application Subsystems

### Access Control

- Authenticate users.
- Retrieve accessible products.
- Evaluate user permissions.

### Document Management

- Create release notes.
- Update release notes.
- View release notes.
- Create roadmaps.
- Update roadmaps.
- View roadmaps.
- Coordinate document downloads.

## Architectural Rules

- Controllers delegate use cases to application services.
- Domain entities enforce domain rules.
- Persistence components manage data storage.
- Presentation-specific concerns remain in Renoir.App.
- Application workflows must be independently testable.
