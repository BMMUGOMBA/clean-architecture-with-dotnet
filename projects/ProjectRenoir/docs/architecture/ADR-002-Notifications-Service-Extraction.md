
# ADR-002: Notifications Service Extraction

## Status

Experimental

## Context

Renoir currently uses an in-process integration event bus
to communicate with its Notifications module.

## Decision

Create an independently deployable Notifications API
as a service extraction prototype.

Retain the existing modular monolith as the primary
application architecture.

## Communication

The prototype receives JSON notification requests over HTTP.

A future integration may use a message broker and
transactional outbox for asynchronous delivery.

## Migration Strategy

1. Establish the notification contract.
2. Build and test an independent Notifications API.
3. Introduce a transport adapter.
4. Implement reliable message delivery.
5. Introduce idempotent processing.
6. Monitor the extracted service.
7. Gradually migrate notification traffic.

## Consequences

The service can be deployed independently.

Network failures, security, monitoring and distributed
consistency introduce additional complexity.
