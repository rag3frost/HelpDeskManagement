# HelpDeskManagement

Help Desk Ticket Management System built with ASP.NET Core Web API, SQL Server/Entity Framework Core, Repository Pattern, ASP.NET Core MVC, HttpClient service layer, xUnit, and Moq.


## Projects

- **HelpDesk.Api**: REST API, EF Core SQL Server context, repository pattern, and `TicketController`.
- **HelpDesk.Mvc**: MVC user interface. Controllers call only `TicketService`, which consumes the API through `HttpClient`.
- **HelpDesk.Tests**: Moq-based xUnit controller tests; no SQL Server connection is used.

## Prerequisites

- .NET 8 SDK
- SQL Server LocalDB (or update `HelpDesk.Api/appsettings.json` with your SQL Server connection string)

## Run it

1. Create the SQL Server database by opening `Database/HelpDeskManagementDb.sql` in SQL Server Management Studio and executing it. Alternatively, use the EF Core migration below.
2. Open `HelpDeskManagement.sln` in Visual Studio.
3. In the Package Manager Console, select `HelpDesk.Api` and run:
   ```powershell
   Update-Database
   ```
4. Run `HelpDesk.Api`, note its HTTPS URL, and place it in `HelpDesk.Mvc/appsettings.json` as `ApiBaseUrl`.
5. Run `HelpDesk.Mvc`.
6. Run tests with `dotnet test`.

## API endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/Ticket/All` | Get all tickets |
| GET | `/api/Ticket/{id}` | Get ticket by ID |
| POST | `/api/Ticket` | Create a ticket |
| PUT | `/api/Ticket/{id}` | Update a ticket |
| DELETE | `/api/Ticket/{id}` | Delete a ticket |
| GET | `/api/Ticket/Status/{status}` | Filter by status |

Valid priorities: Low, Medium, High. Valid statuses: Open, In Progress, Closed.
