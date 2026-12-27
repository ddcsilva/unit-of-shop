# UnitOfShop

![ASP.NET Core 10](https://img.shields.io/badge/ASP.NET%20Core%2010-57606A?style=flat)
![EF Core](https://img.shields.io/badge/EF%20Core-57606A?style=flat)
![SQLite](https://img.shields.io/badge/SQLite-57606A?style=flat)
[![Build and tests](https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET/actions/workflows/ci.yml)

UnitOfShop is a small orders API for exploring the Repository and Unit of Work patterns in C#. Create an order, then reuse its number with a different customer. SQLite rejects the duplicate, and the transaction rolls back the second customer’s registration.

[Getting started](#getting-started) · [Try the rollback](#usage) · [Technical decisions](#technical-decisions) · [Tests](#tests)

| Request to `POST /v1/pedidos` | Response | Customers after the request |
| --- | --- | --- |
| `PED-001` for Ana Lima | `201 Created` | Ana Lima |
| `PED-001` for Bruno Reis | `409 Conflict` | Ana Lima |

## Features

| Endpoint | Action | Responses |
| --- | --- | --- |
| `POST /v1/pedidos` | Register a customer and create an order in one transaction | `201` created, `400` invalid input, `409` duplicate number |
| `GET /v1/pedidos/{id}` | Retrieve an order and its customer | `200` found, `404` missing |
| `GET /v1/clientes` | List customers in registration order | `200` with a JSON array |

Each successful order creates a new customer, even if the name already exists. Both `numero` and `nomeCliente` are required, with limits of 40 and 120 characters respectively. The API trims surrounding whitespace. Order numbers are case-sensitive.

## Tech stack

| Component | Technology | Role |
| --- | --- | --- |
| HTTP API | C#, ASP.NET Core 10 | Request validation and controller routes |
| Persistence | Entity Framework Core 10, SQLite | Change tracking, transactions and order number uniqueness |
| API documentation | Swagger UI | Interactive requests with a predefined example |
| Integration tests | xUnit, WebApplicationFactory | HTTP requests against an isolated SQLite database |

## Getting started

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then run the following commands in a terminal.

```sh
git clone https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET.git
cd Exemplo-Unit-of-Work-ASPNET
dotnet run --project UnitOfShop
```

Open [Swagger UI](http://localhost:5000/swagger) using the default development profile. The local API requires no authentication. On first launch, it creates `UnitOfShop/unitofshop.db`. The file persists across restarts, and SQLite runs without a separate database server.

## Usage

### 1. Create an order

In Swagger UI, expand `POST /v1/pedidos` and submit the prefilled example. Alternatively, run this command in a second terminal.

```sh
curl -i http://localhost:5000/v1/pedidos \
  -H 'Content-Type: application/json' \
  -d '{"numero":"PED-001","nomeCliente":"Ana Lima"}'
```

The API returns `201 Created` with the order URL in the `Location` header. With an empty database, the response body looks like this.

```json
{
  "id": 1,
  "numero": "PED-001",
  "cliente": { "id": 1, "nome": "Ana Lima" }
}
```

### 2. Reuse the order number

```sh
curl -i http://localhost:5000/v1/pedidos \
  -H 'Content-Type: application/json' \
  -d '{"numero":"PED-001","nomeCliente":"Bruno Reis"}'
```

The unique index on `Pedidos.Numero` rejects the second insert. The API returns `409 Conflict` with the title “Já existe um pedido com esse número.”

### 3. Verify the rollback

```sh
curl http://localhost:5000/v1/pedidos/1
curl http://localhost:5000/v1/clientes
```

The order still belongs to Ana. The customer list contains only her record.

```json
[{"id":1,"nome":"Ana Lima"}]
```

To repeat the exercise, choose a fresh order number for both requests and use the order ID from the first response.

## Technical decisions

**One commit per order.** [PedidoService](UnitOfShop/Services/PedidoService.cs) coordinates two [repositories](UnitOfShop/Repositories) that share the same [DataContext](UnitOfShop/Data/DataContext.cs) for the duration of the request.

```csharp
clientes.Adicionar(cliente);
pedidos.Adicionar(pedido);
await unitOfWork.CommitAsync(cancellationToken);
```

The repositories register both changes. [UnitOfWork](UnitOfShop/Data/UnitOfWork.cs) calls `SaveChangesAsync` once, so EF Core runs both inserts in a single transaction. If the order insert fails, EF Core rolls back the customer insert too.

**An explicit commit boundary.** EF Core’s `DbContext` already implements Unit of Work. The [IUnitOfWork](UnitOfShop/Data/IUnitOfWork.cs) interface makes the commit visible in the service while keeping SQLite error handling in the data layer.

## Tests

Run the test suite from the repository root.

```sh
dotnet test
```

The [integration tests](UnitOfShop.Tests/PedidosTests.cs) use a temporary SQLite file per test. They cover order creation and retrieval, blank fields, missing orders and duplicate numbers. After a conflict, the rollback test checks the customer list over HTTP and reads the original order through a fresh database context.

## Origin and credits

The [January 2023 example](https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET/commit/44f186b905d4c92015b82fd4bb4a62379ea00fbf) used .NET 5 and EF Core’s in-memory provider. The [.NET 10 update](https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET/commit/9671ec0fc67dc74e53f8ee2c20ca4cdafb8de10e) introduced SQLite, request validation and integration tests to demonstrate rollback against a relational database.

### Study resources

- [ASP.NET Core APIs – Repository Pattern e Unit of Work](https://www.youtube.com/watch?v=HdsRpSK4PUg) by André Baltieri (video in Portuguese)
- [Using transactions in EF Core](https://learn.microsoft.com/en-us/ef/core/saving/transactions) by Microsoft ([Portuguese edition](https://learn.microsoft.com/pt-br/ef/core/saving/transactions))
