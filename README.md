# VerticleSlice_CQRS

A modern **Clean Architecture** implementation using **Vertical Slice Architecture** and **CQRS** pattern in **.NET**.

---

### 🏗️ Architecture Followed

- **Primary Architecture**: Vertical Slice Architecture
- **Secondary**: Clean Architecture (Onion Architecture inspired)
- **CQRS** (Command Query Responsibility Segregation)
- **MediatR** for Commands & Queries handling

### 💻 Technologies & Tools

- **Language**: C# 12
- **Framework**: .NET 8
- **Architecture Pattern**: Vertical Slice + Clean Architecture
- **Mediation**: MediatR
- **Validation**: FluentValidation
- **Object Mapping**: AutoMapper / Mapster
- **Database**: Entity Framework Core (Code First)
- **Others**: Result Pattern, Global Exception Handling, Logging, Dependency Injection

### 📁 Project Structures
VerticleSlice_CQRS/
├── Domain/                 # Entities, Value Objects, Enums, Domain Events
├── Feature/                # All Features (Vertical Slices)
│   └── Product/
│       ├── Commands/
│       ├── Queries/
│       ├── Handlers/
│       └── DTOs/
├── Infrastructure/         # DbContext, Repositories, Configurations, Migrations
├── VerticleSlice_CQRS/     # Presentation Layer (Controllers, Program.cs, Middleware)
└── VerticleSlice_CQRS.sln
