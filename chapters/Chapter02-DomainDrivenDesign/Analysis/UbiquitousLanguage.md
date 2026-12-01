# Ubiquitous Language — Project Renoir

## 1. Purpose

Establish a consistent business vocabulary for analyzing and designing the software product lifecycle management domain.

The terminology should be reflected in requirements, documentation, application workflows, source code and automated tests.

## 2. Domain glossary

| Term | Preliminary definition |
|---|---|
| Product | A software offering managed by the platform. |
| Release | A particular delivery or version of a software product. |
| Version | An identifier distinguishing one software release from another. |
| Release Notes | Information describing changes associated with a release. |
| Roadmap | A representation of planned product developments. |
| Roadmap Item | An individual planned development or capability. |
| Milestone | A significant planned achievement or delivery target. |
| Contributor | A person who participates in the development or management of a product. |
| Product Manager | A person responsible for coordinating product-related activities. |
| Release Manager | A person responsible for coordinating release-related activities. |
| Permission | Authorization to perform a specified operation. |
| Role | A named grouping of responsibilities or permissions. |

## 3. Business operations

| Operation | Preliminary meaning | Candidate code identifier |
|---|---|---|
| Register Product | Introduce a product into the platform. | RegisterProduct |
| Create Release | Establish a release for a product. | CreateRelease |
| Revise Release Notes | Modify release documentation. | ReviseReleaseNotes |
| Approve Release | Authorize a release to progress toward publication. | ApproveRelease |
| Publish Release | Make release information available to its intended audience. | PublishRelease |
| Archive Release | Retain historical release information while removing it from active use. | ArchiveRelease |
| Create Roadmap Item | Record a planned product development. | CreateRoadmapItem |
| Assign Contributor | Associate a contributor with a product or responsibility. | AssignContributor |
| Grant Permission | Authorize a user to perform an operation. | GrantPermission |

## 4. Candidate release states

- Draft
- Approved
- Published
- Archived

These states represent an illustrative lifecycle and are subject to business validation.

## 5. Terminology requiring clarification

- Product versus application.
- Release versus version.
- Contributor versus developer.
- Roadmap item versus feature.
- Milestone versus deadline.
- Release notes versus product documentation.
- Role versus permission.
- Archiving versus deleting a release.

## 6. Naming conventions

- Use agreed business nouns for domain concepts.
- Use agreed business verbs for business operations.
- Avoid unexplained abbreviations.
- Avoid technical implementation terminology when naming business workflows.
- Do not introduce synonyms without determining whether they represent distinct concepts.
- Update the glossary and corresponding software when business terminology changes.

## 7. Open business questions

1. Is approval mandatory before publication?
2. Can a published release be revised?
3. Must every release have a unique version within its product?
4. Can contributors belong to multiple products?
5. Is archiving reversible?
6. Which roles may create, approve or publish releases?
7. Does each product maintain an independent roadmap?

## 8. Status

Draft strategic analysis.

The definitions and workflows are educational hypotheses. They must be validated against actual business requirements and the original Project Renoir implementation before being treated as authoritative.