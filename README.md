# Online Book Store

An ASP.NET Core MVC university assignment project for a responsive Online Book Store. It includes customer authentication, role-based admin features, EF Core Code First data access, SQL Server support, Bootstrap 5 UI, jQuery, AJAX cart/search actions, validation, seed data, custom error pages, and logging middleware.

## Features

- Customer signup, login, logout, profile update, and change password
- ASP.NET Core Identity with `Admin` and `Customer` roles
- Seeded admin account:
  - Email: `admin@bookstore.com`
  - Password: `Admin@123`
- Public book catalog with details page
- AJAX book search and category filtering
- Admin book management: add, edit, delete, search, inventory fields
- Live AJAX ISBN validation in the admin book form
- Shopping cart with AJAX add, remove, and quantity update
- Checkout and order placement
- Customer order history and order details
- Pending order cancellation
- Admin dashboard with total books, customers, orders, and completed-order revenue
- Admin order management with status updates
- Admin customer list and customer order history
- Bootstrap 5 responsive UI
- Data annotations, client-side validation, and server-side validation
- Custom error and 404 pages
- ASP.NET Core logging middleware

## Technologies Used

- ASP.NET Core MVC .NET 8
- Entity Framework Core 8
- SQL Server / LocalDB
- ASP.NET Core Identity
- HTML5, CSS3, Bootstrap 5
- JavaScript, jQuery, AJAX
- Razor Views

## Project Structure

```text
online-book-store
├── OnlineBookStore.Web
│   ├── Controllers
│   ├── Views
│   ├── ViewModels
│   ├── wwwroot
│   │   ├── css
│   │   ├── js
│   │   └── images
│   ├── Areas
│   │   └── Admin
│   ├── Middleware
│   └── Program.cs
├── OnlineBookStore.Data
│   ├── Context
│   ├── Configurations
│   └── Migrations
├── OnlineBookStore.Models
│   ├── Entities
│   └── ViewModels
├── Database
│   └── OnlineBookStore.sql
├── OnlineBookStore.sln
└── README.md
```

## Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- SQL Server Express or SQL Server LocalDB
- SQL Server Management Studio is optional

## Database Setup

The default connection string is in `OnlineBookStore.Web/appsettings.json`:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=OnlineBookStoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

You may change it to your SQL Server instance, for example:

```json
"DefaultConnection": "Server=.;Database=OnlineBookStoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

The recommended setup is EF Core Code First migrations. The app also calls `Database.MigrateAsync()` on startup and then seeds roles, admin user, categories, and books.

## Migration Commands

Open a terminal in the project root:

```bash
dotnet restore
dotnet ef database update --project OnlineBookStore.Data --startup-project OnlineBookStore.Web
```

To add a new migration after changing models:

```bash
dotnet ef migrations add MigrationName --project OnlineBookStore.Data --startup-project OnlineBookStore.Web
dotnet ef database update --project OnlineBookStore.Data --startup-project OnlineBookStore.Web
```

## SQL Script

`Database/OnlineBookStore.sql` creates the database and custom store tables and inserts the catalog seed data. For the full application, prefer EF migrations because ASP.NET Core Identity tables and password hashes are created and managed correctly through Identity.

## Running the Project

1. Open `OnlineBookStore.sln` in Visual Studio 2022.
2. Set `OnlineBookStore.Web` as the startup project.
3. Confirm the connection string in `appsettings.json`.
4. Run the EF migration command or simply start the application.
5. Browse the application and log in with the seeded admin account.

## Default Admin Credentials

```text
Email: admin@bookstore.com
Password: Admin@123
```

## Seed Data

Categories:

- Programming
- Database
- AI
- Networking
- Software Engineering

Books:

- C# 12 in Depth
- ASP.NET Core MVC Workshop
- SQL Server for Developers
- Entity Framework Core Recipes
- Machine Learning Foundations
- Practical AI Systems
- Computer Networks Illustrated
- Network Security Essentials
- Clean Software Engineering
- Design Patterns with .NET



## Notes

- Admin pages are protected with `[Authorize(Roles = "Admin")]`.
- Customer/cart/order actions require authenticated users.
- Anti-forgery tokens are used on form posts and AJAX post requests.
- The seeded admin password is created through `UserManager`, so it uses ASP.NET Core Identity password hashing.
