# Transaction Fee Calculator — Modular Architecture

## 1. Overview

The Transaction Fee Calculator is an educational .NET 10 application demonstrating modular software architecture, separation of concerns, dependency injection and the Strategy design pattern.

## 2. Architecture classification

The application uses a modular, single-deployment architecture.

It consists of a console presentation project, a Core business library and an automated testing project.

It does not require independent network services or distributed infrastructure.

## 3. Component responsibilities

| Component | Responsibility |
|---|---|
| Program.cs | User interaction and policy selection |
| FeeCalculator | Validation, calculation orchestration and rounding |
| IFeePolicy | Fee calculation contract |
| PercentageFeePolicy | Configurable percentage calculation |
| FixedFeePolicy | Fixed transaction charges |
| NoFeePolicy | Fee-free transactions |
| TieredFeePolicy | Amount-based transaction charges |

## 4. Dependency management

The presentation and testing projects depend on the Core project.

The Core project has no project references to presentation or testing.

FeeCalculator delegates the variable calculation algorithm to an IFeePolicy implementation supplied through constructor injection.

The parameterless constructor retains the default percentage policy for backwards compatibility.

## 5. Modularity principles

- Separation of Concerns
- Loose coupling
- High cohesion
- Explicit contracts
- Interface-based polymorphism
- Dependency injection
- Testability
- Open/Closed Principle

## 6. Deployment

The console application and its required Core assembly are distributed as one deployable application.

The testing assembly is excluded from production deployment.

## 7. Architectural decisions

A separate infrastructure layer is unnecessary because the application currently has no external persistence or integration requirements.

Independent microservices are unnecessary because the calculation policies do not require independent deployment, network communication or scaling.

Additional fee policies can be implemented without modifying the existing calculation workflow.

## 8. Testing strategy

The solution contains 33 planned automated test cases covering:

- Standard transaction fees
- Alternative percentage rates
- Fixed transaction fees
- Fee-free transactions
- Tiered fee boundaries
- Decimal rounding
- Invalid transaction amounts
- Invalid policy configuration
- Null dependency validation

Test execution results are verified using dotnet test.

## 9. Limitations

The application uses fictional transaction fee requirements.

It does not implement production banking tariff management, currency-specific rounding, authorization, transaction processing or regulatory controls.

## 10. Conclusion

Logical modularity does not require distributed deployment. A well-organized single-deployment application can provide maintainability, extensibility and testability without unnecessary operational complexity.