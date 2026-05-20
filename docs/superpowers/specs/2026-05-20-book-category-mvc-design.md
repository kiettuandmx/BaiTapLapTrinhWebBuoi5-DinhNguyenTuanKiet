# Book Category MVC Design

**Goal:** Build a simple ASP.NET Core MVC sample project using Entity Framework Core Code First with MySQL on Laragon, centered on `Book` and `Category`, and able to run migrations successfully.

## Scope

This project is intentionally minimal and follows the teaching flow from the PDF:
- Create entity classes
- Create `DbContext`
- Configure EF Core with MySQL
- Generate and apply migrations
- Build basic MVC CRUD screens for `Book`

The project will not include authentication, file upload, repository/service layers, advanced validation, or complex UI styling.

## Project Structure

One ASP.NET Core MVC project with these main areas:
- `Models`
  - `Category`
  - `Book`
- `Data`
  - `AppDbContext`
- `Controllers`
  - `BooksController`
- `Views/Books`
  - `Index`
  - `Create`
  - `Edit`
  - `Details`
  - `Delete`

## Data Model

### Category
- `Id` (`int`)
- `Name` (`string`)

### Book
- `Id` (`int`)
- `Title` (`string`)
- `Author` (`string`)
- `Price` (`decimal`)
- `ImageUrl` (`string`)
- `CategoryId` (`int`)

### Relationship
- One `Category` has many `Book`
- One `Book` belongs to one `Category`

## Database Approach

The project will use EF Core Code First with the Pomelo MySQL provider. The database connection will target MySQL from Laragon through a connection string in `appsettings.json`.

The migration flow to support:
- `dotnet ef migrations add InitialCreate`
- `dotnet ef database update`

## UI and Behavior

The UI is intentionally simple:
- `Books/Index`: list all books with category name
- `Books/Create`: add a book
- `Books/Edit`: edit a book
- `Books/Details`: view a book
- `Books/Delete`: delete a book

The create/edit forms will use a dropdown populated from the `Category` table.

## Validation

Only basic validation will be included:
- Required fields for `Title`, `Author`, `CategoryId`
- Numeric validation through the `Price` type

This keeps the sample close to a classroom example while still runnable.

## Configuration

The project will include:
- EF Core packages
- Pomelo MySQL provider
- EF Core tools package for migrations

`Program.cs` will register `AppDbContext` with `UseMySql(...)`.

## Success Criteria

The work is complete when:
- The MVC project builds successfully
- The EF Core model includes `Book` and `Category`
- A migration can be created successfully
- The MySQL database can be updated from the migration
- The CRUD pages for `Book` run successfully
