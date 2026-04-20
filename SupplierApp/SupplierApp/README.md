# SupplierApp – POC (EnverSoft Mini Project)

A 3-tier supplier management application built with **C# / .NET 8**, **ASP.NET Core**, **Entity Framework Core**, and **MS-SQL Server**.

---

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│  Tier 1 – Presentation (SupplierApp.Web)                    │
│  ASP.NET Core MVC  •  Razor Views  •  localhost:5002        │
└──────────────────────────┬──────────────────────────────────┘
                           │ HTTP (JSON)
┌──────────────────────────▼──────────────────────────────────┐
│  Tier 2 – Services (SupplierApp.API)                        │
│  ASP.NET Core Web API  •  Swagger UI  •  localhost:5001     │
└──────────────────────────┬──────────────────────────────────┘
                           │ EF Core
┌──────────────────────────▼──────────────────────────────────┐
│  Tier 3 – Repository (SupplierApp.Repository)               │
│  EF Core 8  •  Repository Pattern  •  MS-SQL Server         │
└─────────────────────────────────────────────────────────────┘
```

---

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 8.0+ |
| SQL Server | LocalDB / Express / Developer / Standard |
| Visual Studio 2022 or VS Code | Any recent version |

---

## Getting Started

### 1. Clone / open the solution

```bash
git clone <your-repo-url>
cd SupplierApp
```

### 2. Configure the database connection

Edit **`SupplierApp.API/appsettings.json`** if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SupplierAppDb;Trusted_Connection=True;"
}
```

For a named SQL Server instance, use:
```
Server=YOUR_SERVER\\SQLEXPRESS;Database=SupplierAppDb;Trusted_Connection=True;
```

### 3. Apply EF Core migrations (creates DB + seeds data)

```bash
cd SupplierApp.API
dotnet ef database update
```

> **Alternative:** Run `database-setup.sql` manually in SSMS or Azure Data Studio.

### 4. Run both projects

**Terminal 1 – API:**
```bash
cd SupplierApp.API
dotnet run
# Listening on http://localhost:5001
# Swagger UI: http://localhost:5001/swagger
```

**Terminal 2 – Web frontend:**
```bash
cd SupplierApp.Web
dotnet run
# Listening on http://localhost:5002
```

Then open **http://localhost:5002** in your browser.

---

## Features

| Screen | URL | Description |
|--------|-----|-------------|
| Supplier List | `/Supplier/Index` | Browse all suppliers in the database |
| Add Supplier | `/Supplier/Add` | Input form – company name + telephone |
| Search | `/Supplier/Search?name=...` | Search by company name, displays telephone |

---

## API Endpoints (Swagger at `/swagger`)

| Method | Route | Description |
|--------|-------|-------------|
| `GET`  | `/api/suppliers` | List all suppliers |
| `GET`  | `/api/suppliers/{id}` | Get by ID |
| `GET`  | `/api/suppliers/search?name=` | Search by name |
| `POST` | `/api/suppliers` | Create new supplier |
| `PUT`  | `/api/suppliers/{id}` | Update supplier |
| `DELETE` | `/api/suppliers/{id}` | Delete supplier |

---

## Project Structure

```
SupplierApp/
├── SupplierApp.sln
├── database-setup.sql                   ← Manual SQL alternative
│
├── SupplierApp.Repository/              ── TIER 3 (Data)
│   ├── Models/Supplier.cs
│   ├── Data/AppDbContext.cs             ← EF Core context + seed data
│   └── Repositories/
│       ├── ISupplierRepository.cs
│       └── SupplierRepository.cs
│
├── SupplierApp.API/                     ── TIER 2 (Services)
│   ├── Controllers/SuppliersController.cs
│   ├── DTOs/SupplierDtos.cs
│   ├── Migrations/
│   ├── Program.cs
│   └── appsettings.json
│
└── SupplierApp.Web/                     ── TIER 1 (Presentation)
    ├── Controllers/SupplierController.cs
    ├── Models/SupplierViewModels.cs
    ├── Views/
    │   ├── Supplier/
    │   │   ├── Index.cshtml             ← All suppliers
    │   │   ├── Add.cshtml               ← Add form
    │   │   └── Search.cshtml            ← Search screen
    │   └── Shared/_Layout.cshtml
    ├── wwwroot/css/site.css
    ├── Program.cs
    └── appsettings.json
```

---

## Technology Stack

- **Runtime:** .NET 8
- **API:** ASP.NET Core Web API
- **Frontend:** ASP.NET Core MVC + Razor Pages
- **ORM:** Entity Framework Core 8
- **Database:** Microsoft SQL Server (LocalDB / Express / Developer)
- **API Docs:** Swashbuckle / Swagger UI
