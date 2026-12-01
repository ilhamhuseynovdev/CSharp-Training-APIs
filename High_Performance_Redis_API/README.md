# ⚡ High-Performance E-Commerce API (Redis Caching)

A high-performance RESTful backend service upgraded to **.NET 10**, integrating **Redis Distributed Caching** to minimize database load and protect external APIs from rate-limiting. This project implements industry-standard **Cache-Aside** and **Cache Invalidation** patterns.

## 🚀 Key Features Implemented

- **Upgraded to .NET 10:** Migrated the codebase and dependencies to `.NET 10` for improved runtime performance and modern framework capabilities.
- **Decoupled Cache Abstraction (`ICacheService`):** Built a reusable `RedisCacheService` wrapping `IDistributedCache` and `System.Text.Json` serialization to keep business services clean and decoupled from caching infrastructure.
- **Cache-Aside Pattern (Database & External API):**
  - **Product Listings:** Paginated product queries (`products_page{x}_size_{y}`) are cached in Redis for **10 minutes**, serving repeated requests directly from in-memory storage.
  - **Currency Exchange Rates:** External `HttpClient` calls for AZN-to-USD rates are cached for **1 hour**, drastically reducing third-party latency and rate-limit risks.
- **Pattern-Based Cache Invalidation:** Utilized `IConnectionMultiplexer` to dynamically scan and purge all stale paginated product keys (`*products_*`) whenever a product is created or updated.
- **Core E-Commerce Capabilities:** Retains secure `multipart/form-data` image uploads (`wwwroot`), data pagination (`Skip`/`Take`), and standardized `ServiceResult<T>` responses.

## 🛠️ Endpoints Overview

### Products (`/api/products`)

- `GET /api/products?pageNumber={x}&pageSize={y}` - Retrieves paginated products (served from Redis cache if available, otherwise queries PostgreSQL and caches the result).
- `POST /api/products/create-product` - Uploads product image, saves the new product, and invalidates cached product pages.
- `PUT /api/products/{id}` - Updates product details/image and invalidates stale cache entries.

### Carts (`/api/carts`)

- `POST /api/carts/addtocart` - Adds items to the user's active cart.
- `GET /api/carts/allcarts/{userId}` - Retrieves the active cart with AZN and cached USD exchange rate totals.
- `POST /api/carts/checkout/{userId}` - Processes checkout and updates stock inventory.

## ⚙️ How to Run

1. Clone the repository and navigate to `08_High_Performance_Redis_API`.
2. Ensure the **.NET 10 SDK** is installed.
3. Start a local Redis instance using Docker:
   ```bash
   docker run -d --name redis-ecommerce -p 6379:6379 redis
   ```
