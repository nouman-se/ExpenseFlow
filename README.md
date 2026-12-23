# ExpenseFlow

A web app that helps teams, clubs and small organizations manage expense
claims and always know how much of their budget is left.

![.NET 9](https://img.shields.io/badge/.NET-9-512BD4)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927)
![SignalR](https://img.shields.io/badge/Realtime-SignalR-0B3D2E)
![Bootstrap 5](https://img.shields.io/badge/UI-Bootstrap%205-7952B3)

**Live site:** http://expenseflow.doasp.net

## Overview

Members submit expense claims. The treasurer approves or rejects each
claim, and the remaining budget updates automatically:

`Remaining Budget = Total Budget - Approved Claims`

An approved claim means that the expense was accepted. It does not
confirm that the money has been paid back.

## Features

**Member**

- Sign up, log in and view a profile
- Submit claims and track their status
- An unfinished claim form is kept for 20 minutes
- Live notification when a claim is approved or rejected

**Treasurer**

- Review pending claims (a reason is required to reject one)
- Manage the total budget
- Claims larger than the remaining budget cannot be approved
- Live notification when a member submits a claim

**Admin**

- Change user roles and permissions, and lock or unlock accounts
- Add, rename and delete expense categories

## Technologies

- ASP.NET Core MVC (.NET 9) and Razor Views
- ASP.NET Core Identity
- SQL Server, Entity Framework Core and Dapper
- SignalR
- Bootstrap 5, JavaScript and jQuery Ajax
- xUnit

## Architecture

| Part | Where |
|---|---|
| Generic repository and dependency injection | `Repositories/`, `Program.cs` |
| Role, claim and policy-based authorization | `Controllers/`, `Models/Permissions.cs`, `Program.cs` |
| Customized Identity pages | `Areas/Identity/` |
| In-memory cache | `Repositories/CategoryRepository.cs` |
| Session | `Controllers/MemberController.cs` |
| View components | `ViewComponents/` |
| Custom middleware | `Middleware/RequestLoggingMiddleware.cs` |
| SignalR notifications | `Hubs/` |
| Repository tests | `ExpenseFlow.Tests/` |

Except for the tests, these paths are inside the `ExpenseFlow/` folder.
Entity Framework Core handles Identity, migrations and sample data. Dapper
runs the SQL in the repositories.

## Getting Started

You need Visual Studio 2022 with the .NET 9 SDK and SQL Server LocalDB.

1. Clone this repository.
2. Open `ExpenseFlow/ExpenseFlow.sln` in Visual Studio.
3. Set **ExpenseFlow** as the startup project and press **Ctrl+F5**.

The database, sample data and demo accounts are created on the first run.
Keep an internet connection, because Bootstrap and SignalR load from a CDN.

### Demo Accounts (local copy only)

| Role | Email | Password |
|---|---|---|
| Admin | admin@expenseflow.com | Admin@123 |
| Treasurer | treasurer@expenseflow.com | Treasurer@123 |
| Treasurer (review only) | assistant@expenseflow.com | Treasurer@123 |
| Member | ayesha@expenseflow.com | Member@123 |

The admin and treasurer passwords are different on the live site.

## Running the Tests

In Visual Studio, open **Test > Test Explorer** and click **Run All**.
The tests use a separate LocalDB database and delete it afterwards.

## Deployment

- **Local:** IIS with SQL Server Express
- **Online:** MonsterASP.NET with SQL Server

## Static Prototype

The HTML files and the `css` folder in the root of this repository are the
first static design of the app, made before the ASP.NET Core version.

## Author

**Muhammad Nouman** - [GitHub](https://github.com/nouman-se)
