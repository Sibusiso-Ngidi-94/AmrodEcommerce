# Amrod E-Commerce – Technical Assessment Submission

A full-stack e-commerce web application built with **.NET 8**, **ASP.NET Core MVC**, and a **RESTful WebAPI** backend. Designed to the specifications of the Amrod Web/E-Commerce Developer Technical Assessment.

---

## Project Structure

```
AmrodEcommerce/
├── AmrodEcommerce.sln
├── ANSWERS.md                              ← Written assessment responses
├── README.md                               ← This file
├── docker-compose.yml                      ← Full-stack local Docker setup
├── .gitignore
├── .github/workflows/ci-cd.yml            ← GitHub Actions CI/CD pipeline
│
├── AmrodEcommerce.API/                     ← .NET 8 WebAPI backend
│   ├── Controllers/
│   │   ├── ProductsController.cs           GET /api/products, GET /api/products/{id}
│   │   └── OrdersController.cs             POST /api/orders
│   ├── Models/
│   │   ├── Product.cs                      Product entity (IsPriceOnRequest, IsAvailable)
│   │   └── Order.cs                        OrderRequest, OrderConfirmation, ApiError
│   ├── Data/
│   │   └── ProductDataStore.cs             In-memory ERP data store (10 products)
│   ├── Services/
│   │   └── ProductService.cs               IProductService + IOrderService implementations
│   ├── Properties/launchSettings.json
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Dockerfile
│   └── Program.cs
│
├── AmrodEcommerce.Web/                     ← ASP.NET Core MVC front-end
│   ├── Controllers/
│   │   ├── HomeController.cs               Catalog listing + product detail
│   │   └── CartController.cs               Add, remove, update qty, checkout
│   ├── Models/
│   │   └── ViewModels.cs                   ProductViewModel, CartViewModel, CartItem
│   ├── Services/
│   │   ├── ApiClient.cs                    Typed HTTP client (graceful error handling)
│   │   └── CartService.cs                  Session-backed shopping cart
│   ├── Views/
│   │   ├── Shared/
│   │   │   ├── _Layout.cshtml              Master layout with nav + live cart badge
│   │   │   └── _ValidationScriptsPartial.cshtml
│   │   ├── Home/
│   │   │   ├── Index.cshtml                Product grid + filter/search/sort form
│   │   │   ├── Product.cshtml              Product detail + add-to-cart
│   │   │   └── Error.cshtml
│   │   ├── Cart/
│   │   │   ├── Index.cshtml                Cart table + order summary + checkout
│   │   │   └── OrderConfirmation.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   ├── wwwroot/
│   │   ├── css/site.css                    Responsive, accessible CSS (no framework)
│   │   └── js/site.js                      Vanilla JS: validation, auto-dismiss, UX
│   ├── Properties/launchSettings.json
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Dockerfile
│   ├── web.config                          IIS hosting support
│   └── Program.cs
│
└── AmrodEcommerce.Tests/                   ← xUnit test project (25 tests)
    ├── AmrodEcommerce.Tests.csproj
    ├── ServiceTests.cs                     17 unit tests: ProductService, OrderService, validation
    └── ControllerIntegrationTests.cs       8 controller-level tests with Moq
```

---

## Assessment Coverage

### Front-End (40%)
| Requirement | Status |
|---|---|
| MVC / Razor views | ✅ |
| Responsive product grid | ✅ CSS Grid, auto-fill columns, mobile breakpoints |
| Product detail view on click | ✅ |
| Search / filter by name, price, stock | ✅ |
| Sort: price asc / desc | ✅ + name asc/desc |
| Shopping cart: add / remove / total | ✅ + update quantity, VAT calculation |
| Input validation (price must be numeric) | ✅ Client (HTML5 + JS) + Server (ModelState) |
| Performance: lazy loading, minimal re-renders | ✅ `loading="lazy"`, server-side render (no SPA re-renders) |
| Accessibility: ARIA, alt text | ✅ roles, aria-label, aria-live, skip link |
| SEO: meta tags per product | ✅ dynamic `<meta name="description">` + `<title>` |

### API Integration (30%)
| Requirement | Status |
|---|---|
| Fetch product data | ✅ `GET /api/products` with full query params |
| Update stock levels (ERP simulation) | ✅ `ProductDataStore.UpdateStock` on order |
| Stock ≥ 0 enforced | ✅ Guard in `OrderService` + DB-level guard |
| Prices ≥ 0, R0 handled | ✅ `IsPriceOnRequest` pattern throughout |
| Graceful error handling | ✅ `ApiClient` catches all exceptions, returns safe defaults |
| Unit tests / mock tests | ✅ 25 xUnit tests with Moq |
| .NET WebAPI backend | ✅ |

### C#/.NET Backend (20%)
| Requirement | Status |
|---|---|
| `GET /products` | ✅ with search, filter, sort query params |
| `POST /orders` → confirmation | ✅ returns `OrderConfirmation` with reference |
| Validation & error handling | ✅ Data Annotations + business rule errors |
| JSON → C# model mapping | ✅ System.Text.Json, consistent ApiError shape |
| Unit tests for service methods | ✅ 25 tests across services + controllers |

### Documentation (10%)
| Requirement | Status |
|---|---|
| Architecture & integration reasoning | ✅ ANSWERS.md §1 |
| Data accuracy & system stability | ✅ ANSWERS.md §2 |
| Challenges faced & solutions | ✅ ANSWERS.md §3 |
| CI/CD / deployment considerations | ✅ ANSWERS.md §4 + GitHub Actions workflow + Docker |
| Local run instructions | ✅ Below |

---

## Quick Start (Local)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- Git

### Run (Two Terminals)

```bash
# Terminal 1 — API
cd AmrodEcommerce.API
dotnet run
# API:     http://localhost:5000
# Swagger: http://localhost:5000/swagger
```

```bash
# Terminal 2 — Web App
cd AmrodEcommerce.Web
dotnet run
# Web: http://localhost:5001
```

Open **http://localhost:5001** in your browser.

### Run with Docker Compose

```bash
# From the solution root
docker compose up --build
# API: http://localhost:5000/swagger
# Web: http://localhost:5001
```

### Run All Tests

```bash
dotnet test AmrodEcommerce.Tests/
# Expected: 25 passed, 0 failed
```

---

## API Reference

### `GET /api/products`

| Parameter | Type | Description |
|---|---|---|
| `search` | string | Case-insensitive search on name + description |
| `minPrice` | decimal | Min price filter (≥ 0) |
| `maxPrice` | decimal | Max price filter (≥ 0) |
| `inStock` | bool | `true` = only products with stock > 0 |
| `sortBy` | string | `price_asc` \| `price_desc` \| `name_asc` \| `name_desc` |

### `GET /api/products/{id}`
Returns a single product by ID. `404` if not found.

### `POST /api/orders`

Request body:
```json
{ "productId": 1, "quantity": 5, "notes": "Optional" }
```

Success (`201 Created`):
```json
{
  "orderReference": "AMR-20260328-A3F7C1",
  "productId": 1,
  "productName": "Classic Polo Shirt",
  "quantity": 5,
  "unitPrice": 299.99,
  "totalPrice": 1499.95,
  "placedAt": "2026-03-28T09:15:00Z",
  "status": "Confirmed"
}
```

Error responses all use: `{ "code": "...", "message": "...", "validationErrors": {} }`

| Code | HTTP | Meaning |
|---|---|---|
| `VALIDATION_ERROR` | 400 | Model validation failed |
| `INVALID_FILTER` | 400 | Invalid query parameter |
| `NOT_FOUND` | 404 | Product not found |
| `ORDER_REJECTED` | 422 | Out of stock / Price on Request / insufficient stock |
| `SERVER_ERROR` | 500 | Unexpected internal error |

---

## Key Design Decisions

| Decision | Rationale |
|---|---|
| Two-project solution (API + Web) | API can serve future mobile/partner clients independently |
| In-memory data store | Simulates ERP; swap for EF Core + DB with zero service changes |
| `Price == 0` → "Price on Request" | Clear business rule, not an error state; fully handled in all layers |
| Session-backed cart | Server-controlled; swap for Redis in production with no code changes |
| Vanilla CSS Grid (no Bootstrap) | Smaller payload, full responsive control, no version lock-in |
| `ApiClient` graceful degradation | Catalog page always loads even if API is temporarily unavailable |
| Anti-CSRF tokens on all POST forms | Prevents cross-site request forgery on cart + order actions |
| Non-root Docker user | Principle of least privilege in container runtime |
