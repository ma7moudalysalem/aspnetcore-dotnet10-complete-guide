# ASP.NET Core in .NET 10 - Companion Sample Application

> **This repository contains the companion source code for the book *"ASP.NET Core in .NET 10: The Complete Backend Engineering Guide"* by Mahmoud Salem.**

## About the Book

This is a 20-chapter, publisher-grade technical book covering ASP.NET Core from fundamentals to enterprise architecture. It includes:

- **Part I: Foundations** - .NET 10, MVC, Routing, Razor, EF Core, Security, Patterns
- **Part II: Production Engineering** - JWT, Redis, Logging, Testing, Docker, Observability, gRPC, SignalR
- **Part III: Advanced Topics** - Minimal APIs, Concurrency, SQL Mastery, 50+ Interview Q&A
- **3 Appendices** - Companion app guide, backend mastery, career & platform deep dive
- **120+ code examples**, diagrams, and real-world patterns
- **Copyright watermarked** with author LinkedIn on every page

### Want to Buy the Book?

**Contact the author via LinkedIn to purchase:**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-Mahmoud%20Salem-blue?style=for-the-badge&logo=linkedin)](https://www.linkedin.com/in/ma7moudalysalem)

---

## What This Sample App Demonstrates

This is a fully functional ASP.NET Core .NET 10 application that covers the practical patterns from the book:

| Feature | Book Chapter |
|---------|-------------|
| MVC Controllers & Razor Views | Chapters 3-4 |
| JSON API with `[ApiController]` | Chapters 4, 17 |
| EF Core + SQLite Persistence | Chapter 5, 19 |
| Data Annotations Validation | Chapter 6 |
| Cookie Auth & Role-Based Authorization | Chapter 7 |
| Repository & Service Pattern | Chapter 8 |
| Background Job Queue & Hosted Worker | Chapter 9 |
| Distributed Cache (Memory / Redis) | Chapter 10 |
| Custom Middleware (Timing, Correlation IDs) | Chapters 2, 18 |
| Health Checks & Swagger/OpenAPI | Chapter 11 |
| Unit & Integration Tests | Chapter 12 |
| Docker & Docker Compose | Chapter 13 |
| Diagnostics & Metrics Endpoints | Chapter 14 |
| View Components & Tag Helpers | Chapter 4 |

## Quick Start

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- (Optional) Docker for containerized run

### Run Locally

```bash
dotnet run --project src/SampleApp.Web
```

Open `https://localhost:5001` in your browser.

**Demo credentials:**
- `admin / Pass123$` - Admin role (access to `/operations`)
- `reader / Pass123$` - Reader role

### Run Tests

```bash
dotnet test DotNet10.SampleApp.slnx
```

### Run with Docker + Redis

```bash
docker compose up --build
```

## Project Structure

```
src/
  SampleApp.Web/
    Controllers/         # MVC and API controllers
    Data/                # EF Core DbContext, entities, seed data
    Middleware/          # Request timing, correlation IDs, diagnostics
    Models/              # View models, input models, DTOs
    Services/            # Business logic, caching, background jobs, auth
    TagHelpers/          # Custom Tag Helpers
    ViewComponents/      # Reusable UI components
    Views/               # Razor views organized by controller
    Program.cs           # Application entry point and DI configuration
tests/
  SampleApp.Tests/
    CatalogServiceTests.cs    # Unit tests for service layer
    ApiIntegrationTests.cs    # Integration tests with WebApplicationFactory
    SampleAppFactory.cs       # Test server configuration
```

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/` | Dashboard with catalog stats |
| GET | `/catalog` | MVC catalog listing with search/filter |
| GET | `/catalog/create` | Form validation demo |
| GET | `/operations` | Admin-only background job management |
| GET | `/api/catalog` | JSON catalog API |
| POST | `/api/catalog` | Create catalog item (JSON) |
| GET | `/api/catalog/{id}` | Get single item |
| GET | `/api/meta` | Application metadata |
| GET | `/api/diagnostics` | Recent diagnostic events |
| GET | `/metrics` | Operational metrics |
| GET | `/health` | Health check |
| GET | `/swagger` | OpenAPI UI (development only) |
| GET | `/account/login` | Login page |
| GET | `/account/demologin` | Quick demo login |

## Author

**Mahmoud Salem**

- LinkedIn: [linkedin.com/in/ma7moudalysalem](https://www.linkedin.com/in/ma7moudalysalem)

## License

This code is provided as a companion to the book. You may use it for learning and reference. The book itself is copyrighted material - please contact the author for purchase.

Copyright (c) 2026 Mahmoud Salem. All rights reserved.
