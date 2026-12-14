# Grocery Inventory Management System

ASP.NET Core MVC (.NET 8) + MySQL inventory, POS, and reporting system.

## Default Admin

- Email: `admin@store.local`
- Password: `Admin@123`

## Setup

1. Configure connection string in `appsettings.json`:
   - `ConnectionStrings:DefaultConnection`
2. Optional dev secret:
   - `dotnet user-secrets init`
   - `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=...;database=...;user=...;password=..."`
3. Restore and run:
   - `dotnet restore`
   - `dotnet run`

## Features

- Identity-based authentication and role authorization (`Admin`, `Manager`, `Cashier`)
- Product, category, supplier, stock, purchase order, and alerts management
- POS checkout with stock deduction and low-stock SignalR notifications
- Sales history and CSV reports
- PDF invoice generation (QuestPDF)
- Barcode support and scanner-keyboard integration
- Settings management for store metadata and tax/currency
