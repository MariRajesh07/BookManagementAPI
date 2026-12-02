# Book Management API

## Project Overview

Book Management API is developed using **ASP.NET Core Web API (.NET 8), Entity Framework Core, and SQL Server**.

The project follows a layered architecture using Controller, Service, and Repository patterns.

## Technologies Used

- .NET 8 Web API
- C#
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- ADO.NET

## Project Setup

### 1. Configure SQL Server Connection

Open `appsettings.json` and update the `DefaultConnection` with your local SQL Server instance.

Example using SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BookManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Change the server name according to your local SQL Server installation.

### 2. Apply EF Core Migrations

Open Visual Studio Package Manager Console and execute:

```powershell
Update-Database
```

This creates the database and applies the existing migrations, including:

- Books table
- Sample South Indian book records
- Stored procedures
- Additional citation-related columns

**Note:** EF Core creates the database automatically if it does not already exist.

### 3. Run the Application

Run the project from Visual Studio.

Open Swagger in your browser:

`https://localhost:<port>/swagger`

Use Swagger to execute and test the API endpoints.

---

## Assessment Implementation

### Question 1 – Create a REST API using .Net Core MVC and write a method to return a sorted list of these by Publisher, Author (last, first), then title.

**Endpoint:** `GET /api/books/get-books-sorted-by-publisher`

Implemented using Entity Framework Core LINQ sorting in the Repository layer.

### Question 2 – Write another API method to return a sorted list by Author (last, first) then title

**Endpoint:** `GET /api/books/get-books-sorted-by-author`

Implemented using Entity Framework Core LINQ sorting in the Repository layer.

### Question 3 –If you had to create one or more tables to store the Book data in a SQL Server/Sql Litedatabase, outline the table design along with fields and their datatypes

Created the `Books` table using Entity Framework Core Code First migrations.

### Question 4 – Write stored procedures for steps 1 and 2, and use them in separate API methods toreturnthe same results.

Implemented two SQL Server stored procedures:

- `sp_GetBooksByPublisher`
- `sp_GetBooksByAuthor`

Both stored procedures are created through EF Core migrations.

**API Endpoints:**

- `GET /api/books/publisher`
- `GET /api/books/author`

The Repository layer executes these stored procedures using EF Core `FromSqlRaw()`.

### Question 5 – Write an API method to return the total price of all books in the database.

**Endpoint:** `GET /api/books/total-price`

Returns the total price of all books available in the database.

### Question 6 – Bulk Insert Books

**Endpoint:** `POST /api/books/bulk`

Implemented bulk insertion using two approaches:

**Approach 1 – EF Core AddRangeAsync**

- Adds multiple book records to the DbContext.
- Uses a single `SaveChangesAsync()` call to persist the collection.
- EF Core manages the transaction for the save operation.

**Approach 2 – SQL Server SqlBulkCopy**

- AddRangeAsync with one SaveChangesAsync is simple and portable, but EF sends inserts in batches. SqlBulkCopy streams all rows in a single operation, so it is the better fit for 'one call to the DB server'. It is SQL Server only and bypasses EF validation

`SqlBulkCopy` provides a more efficient approach for inserting large datasets.

### Question 7 – MLA Citation

Added a read-only `[NotMapped]` property named `MlaCitation` in the Book model.

### Question 8 – Chicago Citation

Added a read-only `[NotMapped]` property named `ChicagoCitation` in the Book model.

Both MLA and Chicago citations are automatically included in API responses containing Book objects.

---

## Architecture

The project follows a layered architecture:

```text
BookManagementAPI
│
├── Controllers
│   └── BooksController.cs
│
├── Services
│   ├── IBookService.cs
│   └── BookService.cs
│
├── Repositories
│   ├── IBookRepository.cs
│   └── BookRepository.cs
│
├── Data
│   └── AppDbContext.cs
│
├── Models
│   └── Book.cs
│
├── Migrations
│
├── Program.cs
└── appsettings.json
```

## Design Patterns and Concepts

- **Repository Pattern:** Separates database access logic from business logic.
- **Service Layer:** Handles application operations and communicates with repositories.
- **Dependency Injection:** Registers services and repositories using ASP.NET Core DI.
- **Interface-based Design:** Uses interfaces for loose coupling.
- **Async/Await:** Uses asynchronous database operations.
- **Entity Framework Core:** Handles database access and migrations.
- **Stored Procedures:** Executes database-side sorting operations.

## Testing

All API endpoints can be tested using Swagger.

The project includes sample book records for testing sorting, total price, and citation generation.

