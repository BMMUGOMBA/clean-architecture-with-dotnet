# clean-architecture-with-dotnet

# Clean Architecture with .NET

## Overview

A practical, chapter-by-chapter study of *Clean Architecture with .NET* by Dino Esposito, published by Microsoft Press in 2024.

## Objectives

- Master enterprise software architecture.
- Understand Domain-Driven Design.
- Implement Clean Architecture using C# and .NET.
- Develop maintainable, testable and loosely coupled software.
- Rebuild Project Renoir from scratch.
- Develop independent software engineering and architectural decision-making skills.

## Technology Stack

- C#
- .NET 8 and .NET 10
- ASP.NET Core
- Blazor
- Entity Framework Core
- Dapper
- SQL
- xUnit
- Git and GitHub
- Visual Studio Code

## Main Project

Project Renoir — a software product documentation, release management and roadmap management application.

## Repository Contents

- Chapter-by-chapter implementations
- Independent programming exercises
- Project Renoir reconstruction
- Architecture documentation
- Automated tests
- Technical assessments
- Learning notes

## Reference

- Author: Dino Esposito
- Book: Clean Architecture with .NET
- Publisher: Microsoft Press
- Publication year: 2024
- Reference repository: https://github.com/Youbiquitous/project-renoir

## 11. Project dependencies

```mermaid
flowchart TD
    Console[Console Application]
    Tests[xUnit Tests]
    Core[Core Library]
    Calculator[FeeCalculator]
    Interface[IFeePolicy]
    Percentage[PercentageFeePolicy]
    Fixed[FixedFeePolicy]
    Free[NoFeePolicy]
    Tiered[TieredFeePolicy]

    Console --> Core
    Tests --> Core
    Core --> Calculator
    Calculator --> Interface

    Percentage -. implements .-> Interface
    Fixed -. implements .-> Interface
    Free -. implements .-> Interface
    Tiered -. implements .-> Interface
```

## Status

Learning and development in progress.