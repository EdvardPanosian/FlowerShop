# FlowerShop API

A C# backend for a flower shop catalog. Customers can browse flowers, view
individual flower details, and filter the catalog by type and price.
The shop owner can sign in and add flowers.

## Tech stack

.NET 10, ASP.NET Core Web API, Entity Framework Core, SQL Server LocalDB,
and ASP.NET Core Identity.

## API endpoints

| Method | Endpoint | Access |
| --- | --- | --- |
| GET | `/api/flowers` | Public |
| GET | `/api/flowers/{id}` | Public |
| POST | `/api/auth/login` | Public |
| POST | `/api/flowers` | Owner |

The catalog supports optional `type`, `minPrice`, and `maxPrice` filters.
Price bounds are inclusive.

## Run locally

1. Open the solution in Visual Studio with the .NET 10 SDK and SQL Server LocalDB installed.
2. In Package Manager Console, select `FlowerShop.Api` as the default project and run:

   ```powershell
   Update-Database -Args '--environment Development'
   ```

3. To enable owner login, open **Manage User Secrets** for `FlowerShop.Api`
   and set `OwnerAccount:Email` and `OwnerAccount:Password`.
   The owner account is created on startup in the Development environment.
4. Run the `https` launch profile and set the base address in `FlowerShop.Api.http`
   to the HTTPS address shown at startup.
5. Sign in with `POST /api/auth/login`. Use the returned `accessToken` in the
   `Authorization: Bearer <token>` header when adding a flower.
