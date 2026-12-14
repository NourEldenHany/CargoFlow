# CargoFlow

**A Multi-Tenant Delivery Operations Management Platform**

> 🚧 **Status: Active Development**

CargoFlow is a B2B SaaS platform designed to help delivery companies manage and organize their delivery operations through a centralized system.

The platform aims to provide delivery companies with the tools to manage shipments, warehouses, employees, drivers, dispatching, and operational performance — while keeping each company's data securely isolated within a shared multi-tenant environment.

---

## 🎯 Project Goals

CargoFlow is both a practical software engineering project and an opportunity to explore and apply software architecture concepts in a real-world scenario.

My main goals are:

- Build a realistic, scalable, multi-tenant business application.
- Strengthen my understanding of **Vertical Slice Architecture (VSA)** through practical implementation.
- Explore the differences between **Vertical Slice Architecture and Clean Architecture**, which I have used in previous projects.
- Understand the trade-offs, benefits, and limitations of both architectural approaches.
- Apply sound database design, security, authentication, and authorization practices.
- Build a complete full-stack application using ASP.NET Core and Angular.
- Practice making architectural decisions based on actual business requirements rather than blindly following patterns or frameworks.

## 🏢 Business Scope

CargoFlow is intended for delivery companies that need to manage their operations.

Each subscribed delivery company represents a separate tenant.

The platform is designed around the following operational areas:

- **Company Management:** Manage company accounts, employees, and roles.
- **Shipment Management:** Create, track, and manage shipments.
- **Warehouse Management:** Manage warehouses and shipment operations.
- **Dispatching:** Assign shipments to drivers and organize delivery operations.
- **Driver Portal:** Provide drivers with access to their assigned deliveries and relevant operations.
- **Operational Dashboards:** Monitor delivery performance and business metrics.
- **Multi-Tenancy:** Ensure secure data isolation between subscribed companies.

These features represent the planned product scope and will be implemented incrementally.

## 🏗️ Architecture

The current architectural direction is a **Modular Monolith organized using Vertical Slice Architecture**.

Key architectural decisions:

- Modular Monolith rather than Microservices.
- Vertical Slice Architecture for organizing features around business use cases.
- ASP.NET Core Controllers.
- Feature-specific handlers with direct Dependency Injection.
- Entity Framework Core and DbContext for data access.
- No Generic Repository or MediatR dependency by default.
- Shared infrastructure and abstractions where they provide genuine value.

An important objective is to compare this approach with the Clean Architecture structure used in my previous projects and evaluate the practical differences through implementation.

## 🛠️ Technology Stack

### Backend
- C#
- ASP.NET Core Web API
- .NET
- Entity Framework Core
- SQL Server
- JWT Authentication
- Refresh Token Rotation
- Role-Based and Policy-Based Authorization

### Frontend
- Angular
- TypeScript
- HTML5
- CSS3
- Bootstrap

### Database & Architecture
- Microsoft SQL Server
- Entity Framework Core Code First
- Shared Database / Shared Schema Multi-Tenancy
- Modular Monolith
- Vertical Slice Architecture

### DevOps & Tools
- Git & GitHub
- Docker
- GitHub Actions
- Swagger / OpenAPI

Some technologies and integrations will be introduced as the project evolves.

## 🔐 Multi-Tenancy Strategy

The initial implementation uses a **Shared Database with a Shared Schema** approach.

- All tenants share the same database.
- Tenant-owned records are associated with a `TenantId`.
- Tenant context is derived from validated authentication claims.
- Data access must enforce tenant isolation to prevent cross-tenant data exposure.

The architecture is designed to keep tenant isolation an explicit responsibility rather than relying on client-provided tenant identifiers.

## 📂 Project Structure

The backend follows a feature-oriented organization. Features are grouped by business capability and use case.

The structure will evolve as new modules are introduced.

## 🚀 Current Development Focus

The current focus is establishing a secure authentication and authorization foundation, including:

- Company and user account foundations.
- Platform administrator authentication.
- JWT access token generation.
- Refresh token persistence and lifecycle.
- Tenant-aware authentication and authorization.

## 📌 Project Philosophy

CargoFlow is being built with an emphasis on understanding the reasoning behind engineering decisions.

The objective is not simply to implement features, but to understand how architecture, database design, security, and business requirements work together in a realistic software system.

---

**Built with C# and ASP.NET Core, with Angular planned for the frontend.**

*This project is actively evolving. Features, architectural decisions, and documentation will be updated throughout development.*
