# ANSWERS.md – Amrod E-Commerce Technical Assessment

---

## 1. Architecture & Integration Reasoning

### Solution Overview

The solution follows a **two-project MVC + WebAPI** architecture:

```
AmrodEcommerce.sln
├── AmrodEcommerce.API   (.NET 8 WebAPI – ports 5000 / 7000)
└── AmrodEcommerce.Web   (.NET 8 MVC – ports 5001 / 7001)
```

**Why separate projects?**  
Separating the API from the MVC web layer allows the API to be consumed by other clients in the future (mobile app, partner integrations, ERP connectors) without coupling them to a single web host. It also enforces a clean data contract boundary via JSON DTOs.

### Front-End Patterns

- **MVC + Razor Views** as specified. Controllers stay thin — they only wire request parameters to service calls and pass view models to views.
- **ViewModels** decouple the API response shape from the view's display concerns (e.g. `DisplayPrice` computed property, truncated descriptions).
- **Session-backed CartService** stores cart state server-side in session JSON. This avoids exposing cart data in client-side storage, where it could be tampered with.
- **Typed HTTP client (`ApiClient`)** centralises all API communication with consistent error handling, JSON deserialisation options, and logging.

### API Design

- RESTful endpoints: `GET /api/products`, `GET /api/products/{id}`, `POST /api/orders`.
- All endpoints return a consistent `ApiError` shape on failure: `{ code, message, validationErrors? }`.
- CORS is scoped to the MVC front-end origin only (not wildcard `*`).
- Swagger/OpenAPI documentation is auto-generated and accessible at `/swagger` in Development.

### Dependency Injection

All services (`IProductService`, `IOrderService`, `CartService`, `ApiClient`) are registered in `Program.cs` and injected into controllers — never instantiated directly. This makes unit testing straightforward via mocking.

---

## 2. Data Accuracy & System Stability

### Stock Validation

- **Stock ≥ 0 enforced at two layers:** the `[Range]` attribute on the model ensures API inputs are validated, and `OrderService.PlaceOrderAsync` checks live stock before confirming.
- **Atomic stock deduction:** `ProductDataStore.UpdateStock` performs a read-check-write in a single synchronous call. In a production database scenario this would use an SQL `UPDATE ... WHERE stock >= quantity` or an EF Core optimistic concurrency check to prevent race conditions.
- **Out-of-stock products** display an "Out of Stock" badge and their add-to-cart form is replaced with a disabled button — preventing invalid order submissions from reaching the API at all.

### Price Validation & R0 Handling

- **Prices ≥ 0** enforced by model validation and service logic.
- **R0 / "Price on Request" products:** A `Price == 0` product sets `IsPriceOnRequest = true`. These products:
  - Display "Price on Request" instead of a price.
  - Cannot be added to the cart (`CartService` rejects them with a clear message).
  - Cannot be ordered via `POST /api/orders` (`OrderService` returns a business error).
  - Show a "Contact Sales" mailto link instead of an Add to Cart button.
  - This approach prevents accidental R0 orders while still surfacing the product in the catalog so customers are aware of it.

### Price Filter Validation

- Client-side: HTML5 `min="0"` attributes + JavaScript `setCustomValidity` prevent numeric nonsense before submission.
- Server-side (API): `minPrice < 0`, `maxPrice < 0`, and `minPrice > maxPrice` are all explicitly rejected with a `400 INVALID_FILTER` response.
- Server-side (MVC): Same checks in `HomeController.Index` populate `ModelState` errors which Razor renders inline next to the relevant field.

### Error Handling Strategy

| Layer | Strategy |
|---|---|
| API Controllers | Try/catch → 500 + logged error. Specific business errors → 422. Not found → 404. Validation → 400. |
| `ApiClient` | `HttpRequestException` caught, logs error, returns empty list / null (graceful degradation — the page still loads). |
| `OrderService` | Returns `(Confirmation?, string?)` tuple — no exceptions for business rule failures. |
| Views | TempData success/error messages surfaced to the user. |

---

## 3. Challenges Faced & Solutions Applied

### Challenge 1 – "Price on Request" Products

**Problem:** The spec requires prices ≥ 0, but some products genuinely have no fixed price. A R0 price is ambiguous — is it free or unlisted?

**Solution:** Introduced `IsPriceOnRequest` as a derived boolean (`Price == 0`). All layers (service, cart, API, view) check this flag and apply specific logic. Dedicated UI treatment (purple badge, "Contact Sales" CTA) makes the intent unambiguous to the user.

### Challenge 2 – Cart Persistence Without a Database

**Problem:** The cart needs to survive page navigations but the spec uses an in-memory setup.

**Solution:** HTTP Session with JSON serialisation. The `CartService` reads/writes the cart JSON from/to `ISession` on every request. Session is backed by `IDistributedMemoryCache` — in production this can be swapped for Redis with zero `CartService` code changes.

### Challenge 3 – Preventing Double-Spend on Checkout

**Problem:** A user with 2 items in their cart could hit a race condition where both stock deductions succeed, but only enough stock exists for one.

**Solution:** For this assessment, the in-memory store's `UpdateStock` performs a synchronous guard. In production, this would be replaced by a database transaction or distributed lock (e.g. Redis `SETNX`) around the stock deduction, and the API `POST /orders` endpoint would be idempotent (accepting a client-generated idempotency key).

### Challenge 4 – API Failure Resilience

**Problem:** The MVC web app depends on the API being available. A hard failure would show unhandled exceptions to the user.

**Solution:** `ApiClient` catches `HttpRequestException` and all exceptions, logs them, and returns safe empty values (empty list, `null`). The MVC views gracefully display "no products found" rather than crashing.

---

## 4. CI/CD & Deployment Considerations

### Local Pipeline (Recommended Setup)

```
Git Push → GitHub Actions
  ├── dotnet build --configuration Release
  ├── dotnet test (unit tests, xUnit)
  ├── docker build (API image + Web image)
  └── docker push → Azure Container Registry
       └── Azure Container Apps deploy (API) + (Web)
```

### Environment Configuration

- `appsettings.json` holds defaults; `appsettings.Production.json` (or environment variables) override secrets and URLs.
- `ApiBaseUrl` in the MVC project's config points to the API's URL. In Docker Compose, this is the service name (e.g. `http://api:5000/`).

### Health Checks (Recommended Addition)

Add `app.MapHealthChecks("/health")` to both projects. The orchestrator (Azure Container Apps / Kubernetes) uses this to restart unhealthy instances automatically.

### HTTPS

- Enforce HSTS in production.
- Use Azure API Management or an NGINX reverse proxy to terminate TLS in front of both apps.

---

## 5. Known Limitations & Production Enhancements

| Area | Current State | Production Enhancement |
|---|---|---|
| Data persistence | In-memory (`ProductDataStore`) | SQL Server / PostgreSQL via EF Core |
| Authentication | None | ASP.NET Core Identity + JWT bearer on API |
| Order history | Not persisted | Orders table with customer FK |
| Cart storage | Server session | Redis-backed distributed cache |
| Image hosting | Placeholder URLs | Azure Blob Storage / CDN |
| Stock concurrency | Synchronous guard | DB-level optimistic concurrency |
| Monitoring | ILogger (console) | Azure App Insights / Serilog + Seq |

---

## How to Run Locally

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- Git

### Steps

```bash
# 1. Clone the repository
git clone <repo-url>
cd AmrodEcommerce

# 2. Start the API (terminal 1)
cd AmrodEcommerce.API
dotnet run
# API running at http://localhost:5000
# Swagger UI at http://localhost:5000/swagger

# 3. Start the MVC Web app (terminal 2)
cd ../AmrodEcommerce.Web
dotnet run
# Web app running at http://localhost:5001

# 4. Open in browser
open http://localhost:5001
```

### Run Tests

```bash
cd AmrodEcommerce
dotnet test
```

### Verify API Endpoints Manually

```bash
# Get all products
curl http://localhost:5000/api/products

# Search with filters
curl "http://localhost:5000/api/products?search=polo&minPrice=100&sortBy=price_asc"

# In-stock only
curl "http://localhost:5000/api/products?inStock=true"

# Single product
curl http://localhost:5000/api/products/1

# Place an order
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"productId": 1, "quantity": 2}'

# Error cases
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"productId": 5, "quantity": 1}'   # out of stock
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"productId": 9, "quantity": 1}'   # price on request
```

### Configuration

Edit `AmrodEcommerce.Web/appsettings.json` to change the API base URL if running on different ports:

```json
{
  "ApiBaseUrl": "http://localhost:5000/"
}
```
