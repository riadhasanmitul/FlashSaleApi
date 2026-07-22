# Flash Sale REST API ⚡

A high-performance, production-quality **Flash Sale REST API** built with **ASP.NET Core (.NET 10)**, **Clean Architecture**, **EF Core**, **SQL Server**, **Redis**, and **Docker**.

Designed to handle flash sale traffic spikes (similar to Amazon, Alibaba, or Daraz flash deals) with strict inventory safety, optimistic concurrency control, sub-millisecond Redis caching, rate limiting, and idempotent order processing.

---

## 🚀 Key Architectural Features

- **Clean Architecture**: Strict layer isolation separating `Domain`, `Application`, `Infrastructure`, `Api`, and `Tests`.
- **Concurrency & Inventory Safety**: 
  - Domain-enforced negative stock prevention.
  - **Optimistic Concurrency Control (OCC)** using SQL Server `RowVersion` timestamps to eliminate lost updates and overselling under load.
  - Automatic `DbUpdateConcurrencyException` in-memory retry loop with backoff.
- **Transactional Order Processing**: Atomic `IDbContextTransaction` wrapping inventory deduction and purchase record insertion.
- **Redis Distributed Caching**: **Cache-Aside Pattern** serving high-volume read queries (`GET /api/v1/flashsales/active`) with sub-millisecond latency, shielding SQL Server from read traffic spikes.
- **Rate Limiting**: Built-in ASP.NET Core `RateLimiter` middleware (`OrderPurchasePolicy`: 5 requests per 10s per User/IP, `QueueLimit = 0`) returning structured **HTTP 429 Too Many Requests**.
- **Idempotent Order Processing**: `Idempotency-Key` HTTP header handling backed by SQL Server unique index constraints, preventing duplicate charges on network retries or user double-clicks.
- **Global Exception Handling & Validation**: Native `.NET 10 IExceptionHandler` standardizing errors using **RFC 7807 Problem Details** with correlation IDs (`TraceId`), automatic payload validation via **FluentValidation**, and structured **Serilog** logging.
- **Containerization & Orchestration**: Multi-stage `Dockerfile` and `docker-compose.yml` orchestrating API, SQL Server 2022, and Redis 7 Alpine with container healthcheck probes.
- **Automated Testing Suite**: 17 xUnit tests using **Moq** and **FluentAssertions** testing domain invariants, validator rules, and Clean Architecture layer boundaries.
- **Empirical Load Testing**: Included **k6 load test script** (`load-test.js`) simulating Virtual User (VU) traffic spikes.

---

## 🛠 Tech Stack

| Component | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core (.NET 10 Web API) |
| **Architecture** | Clean Architecture / Domain-Driven Principles |
| **Database** | SQL Server 2022 |
| **ORM** | Entity Framework Core 10 |
| **Caching** | Redis 7 Alpine (`Microsoft.Extensions.Caching.StackExchangeRedis`) |
| **Security** | ASP.NET Core Identity & JWT Bearer Authentication (HMAC-SHA256) |
| **Validation** | FluentValidation |
| **Logging** | Serilog (Structured JSON Logging) |
| **Rate Limiting** | ASP.NET Core `RateLimiter` Middleware |
| **Testing** | xUnit, Moq, FluentAssertions |
| **Containerization** | Docker & Docker Compose |
| **Load Testing** | k6 Benchmarking Engine |

---

## 📁 Clean Architecture Project Structure

```text
FlashSaleApi/
├── src/
│   ├── FlashSale.Domain/          # Entities (Product, FlashSaleItem, Order), Enums, Value Objects
│   ├── FlashSale.Application/     # DTOs, Interfaces (IOrderService, ICacheService), Validators
│   ├── FlashSale.Infrastructure/  # EF Core DbContext, RedisCacheService, AuthService, Identity
│   └── FlashSale.Api/             # Controllers, GlobalExceptionHandler, Program.cs, Middleware
├── tests/
│   └── FlashSale.Tests/           # xUnit tests (Domain, Concurrency, Idempotency, Architecture)
├── docker-compose.yml             # Container orchestration (API, SQL Server 2022, Redis 7)
├── Dockerfile                     # Multi-Stage Dockerfile (.NET 10 SDK -> ASP.NET Runtime)
├── load-test.js                   # k6 Load Testing scenario script
└── FlashSale.slnx                 # .NET Solution file
```

---

## ⚡ Quickstart: Running with Docker Compose

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) or Docker Engine + Docker Compose.

### 1. Start the Distributed Environment
Run Docker Compose from the root project directory:

```bash
docker compose up --build -d
```

### 2. Verify Container Health
```bash
docker compose ps
```

All 3 containers should report `Up` and `Healthy`:
- **`flashsale-api`**: Listening on `http://localhost:5000`
- **`flashsale-db`**: SQL Server 2022 on port `1433`
- **`flashsale-redis`**: Redis 7 Alpine on port `6380`

### 3. Open Swagger UI
Open your browser and navigate to:
👉 **`http://localhost:5000/swagger`**

---

## 🧪 Running Automated Unit Tests

Execute the complete xUnit test suite:

```bash
dotnet test FlashSale.slnx
```

---

## 📊 Executing Performance Load Testing (k6)

Run the k6 load testing scenario against your containerized API:

```bash
k6 run load-test.js
```

### Measured Scenarios in `load-test.js`:
- **Stage 1 (Warmup & Reads)**: 20 Virtual Users querying `GET /api/v1/flashsales/active` (testing Redis cache sub-millisecond latency).
- **Stage 2 (Traffic Spike)**: 50 Virtual Users submitting concurrent `POST /api/v1/orders` purchase requests with unique `Idempotency-Key` headers (testing OCC retries, transactions, and Rate Limiting).
- **Stage 3 (Ramp Down)**: Clean teardown.

---

## 🔗 Key API Endpoints

### 🔐 Authentication (`/api/v1/auth`)
- `POST /api/v1/auth/register` - Registers a new user account.
- `POST /api/v1/auth/login` - Authenticates user and returns JWT Bearer token.

### 📦 Products (`/api/v1/products`)
- `GET /api/v1/products` - Returns paginated catalog products.
- `GET /api/v1/products/{id}` - Gets product details by ID.
- `POST /api/v1/products` - Creates new catalog product (`[Authorize]`).
- `PUT /api/v1/products/{id}` - Updates product details (`[Authorize]`).
- `DELETE /api/v1/products/{id}` - Deletes product (`[Authorize]`).

### ⚡ Flash Sales (`/api/v1/flashsales`)
- `GET /api/v1/flashsales/active` - Returns active flash sales (**Served from Redis Cache**).
- `GET /api/v1/flashsales/{id}` - Gets flash sale details by ID (**Cached**).
- `POST /api/v1/flashsales` - Schedules new flash sale event & allocates stock (`[Authorize]`).

### 📊 Inventory (`/api/v1/inventory`)
- `GET /api/v1/inventory/{flashSaleItemId}` - Gets real-time stock status (`FlashStock`, `AvailableStock`, `ReservedStock`).
- `POST /api/v1/inventory/deduct` - Executes manual stock deduction (`[Authorize]`).

### 🛒 Orders (`/api/v1/orders`)
- `POST /api/v1/orders` - Purchases flash sale product (**Atomic Transaction**, **OCC Retry**, **Rate Limited**, **Idempotent**).
- `GET /api/v1/orders/{id}` - Gets order receipt by ID (`[Authorize]`).
- `GET /api/v1/orders` - Gets user order history (`[Authorize]`).

---

## 📄 License
This project is open-source under the MIT License.
