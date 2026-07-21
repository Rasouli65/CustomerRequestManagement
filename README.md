# Customer Request Management System

## Overview

Customer Request Management System is a backend application designed to manage customer requests in a call center environment.

The system allows operators to create, search, view, and update customer requests while keeping customer data and request data separated.

The project is designed using Clean Architecture and Domain-Driven Design (DDD) principles.

---

# Architecture

The application follows Clean Architecture:

```
src
│
├── Domain
│   ├── Aggregates
│   ├── Value Objects
│   ├── Domain Exceptions
│   └── Business Rules
│
├── Application
│   ├── Commands
│   ├── Queries
│   ├── DTOs
│   ├── Interfaces
│   └── Validators
│
├── Infrastructure
│   ├── Persistence
│   ├── Repositories
│   └── Entity Configurations
│
└── Api
    ├── Controllers
    ├── Middleware
    └── Dependency Injection
```

---

# Technologies

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* MediatR
* FluentValidation
* Clean Architecture
* Domain-Driven Design (DDD)

---

# Domain Model

## Customer

Responsible for customer information management.

Properties:

* Name
* PhoneNumber

PhoneNumber is implemented as a Value Object to keep validation rules inside the domain layer.

---

## CustomerRequest

Represents a customer's service request.

Properties:

* CustomerId
* RequestType
* Description
* Status
* CreatedDate

CustomerRequest only keeps the Customer identifier and does not directly depend on the Customer aggregate.

---

# Business Rules

* Customer phone number must be valid.
* Duplicate customers cannot be created using the same phone number.
* Every request must belong to an existing customer.
* Request status changes are handled through domain methods.
* Invalid request statuses are not allowed.

---

# API Endpoints

## Create Customer Request

```
POST /api/customer-requests
```

Creates a new customer request.

---

## Get All Requests

```
GET /api/customer-requests
```

Returns all customer requests.

---

## Search Requests

```
GET /api/customer-requests/search
```

Supports searching by:

* Customer name
* Phone number
* Description
* Request status
* Request type

---

## Get Request Details

```
GET /api/customer-requests/{id}
```

Returns details of a specific request.

---

## Update Request Status

```
PATCH /api/customer-requests/{id}/status
```

Updates the status of an existing request.

---

# Error Handling

A global Exception Handling Middleware is implemented to provide consistent API error responses.

Example:

```json
{
  "message": "Phone number is invalid.",
  "statusCode": 400
}
```

---

# Data Access Pattern

The project uses Repository and Unit Of Work patterns.

Repository is responsible for data access, while Unit Of Work manages transaction boundaries and saving changes.

Flow:

```
Controller
    |
    v
Command Handler
    |
    v
Repository
    |
    v
Domain Entity
    |
    v
Unit Of Work
    |
    v
Database
```

---

# Design Decisions

* Separation of Customer and CustomerRequest aggregates.
* Domain rules are kept inside domain entities and value objects.
* Application layer coordinates business use cases.
* Infrastructure layer handles database operations.
* CQRS pattern is used to separate commands and queries.
* Entity Framework Core tracking is used for update scenarios.

---

# Running the Project

1. Configure the database connection string.

2. Apply migrations:

```
Update-Database
```

3. Run the API project.

4. Open Swagger:

```
/swagger
```

and test the available endpoints.

```
```
