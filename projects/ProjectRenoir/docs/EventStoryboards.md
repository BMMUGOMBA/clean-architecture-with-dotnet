# Project Renoir - Event-Based Storyboards

## Storyboard 01: Create Product

Actor: Administrator

Command: CreateProduct

Business Rules:
- The user must be authenticated.
- The user must be an administrator.
- Product information must be valid.

Event: ProductCreated

```mermaid
flowchart TD
    A[Administrator]
    B[Create Product]
    C{Valid and Authorized?}
    D[Create Product Record]
    E[Product Created]
    F[Return Error]

    A --> B
    B --> C
    C -->|Yes| D
    C -->|No| F
    D --> E
```

## Storyboard 02: Create Release Note

Actor: Product Owner or Authorized Contributor

Command: CreateReleaseNote

Business Rules:
- The product must exist.
- The user must have permission.
- Release information must be valid.

Event: ReleaseNoteCreated

```mermaid
flowchart TD
    A[Select Product]
    B[Enter Release Information]
    C{Authorized and Valid?}
    D[Create Release Note]
    E[Release Note Created]
    F[Return Error]

    A --> B
    B --> C
    C -->|Yes| D
    C -->|No| F
    D --> E
```

## Storyboard 03: Add Release Note Item

Actor: Authorized Contributor

Command: AddReleaseNoteItem

Business Rules:
- The release note must exist.
- The contributor must have edit permission.
- The item information must be valid.

Event: ReleaseNoteItemAdded

## Storyboard 04: Create Roadmap

Actor: Product Owner or Authorized Contributor

Command: CreateRoadmap

Event: RoadmapCreated