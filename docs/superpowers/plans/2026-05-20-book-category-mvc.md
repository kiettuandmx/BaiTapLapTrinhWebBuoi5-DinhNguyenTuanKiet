# Book Category MVC Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a simple ASP.NET Core MVC project using Entity Framework Core Code First with MySQL on Laragon, including `Book` and `Category` and working migrations.

**Architecture:** A single ASP.NET Core MVC app contains EF Core entity models, one `AppDbContext`, basic CRUD for `Book`, and startup configuration for the Pomelo MySQL provider. The implementation stays deliberately small so the migration flow and database wiring remain easy to understand and run.

**Tech Stack:** ASP.NET Core MVC, Entity Framework Core, Pomelo.EntityFrameworkCore.MySql, MySQL (Laragon), Razor Views

---

### Task 1: Scaffold the MVC Project

**Files:**
- Create: `BookStoreMvc/`
- Create: `BookStoreMvc/BookStoreMvc.csproj`
- Create: `BookStoreMvc/Program.cs`
- Create: `BookStoreMvc/appsettings.json`

- [ ] **Step 1: Create the MVC project**

```powershell
dotnet new mvc -n BookStoreMvc
```

- [ ] **Step 2: Verify the project was created**

Run:

```powershell
Get-ChildItem 'BookStoreMvc'
```

Expected: project files such as `BookStoreMvc.csproj`, `Program.cs`, `Views`, and `Controllers`

- [ ] **Step 3: Build the new project**

Run:

```powershell
dotnet build
```

Working directory:

```text
BookStoreMvc
```

Expected: `Build succeeded.`

- [ ] **Step 4: Commit**

```bash
git add BookStoreMvc
git commit -m "chore: scaffold asp.net core mvc project"
```

### Task 2: Add EF Core and MySQL Packages

**Files:**
- Modify: `BookStoreMvc/BookStoreMvc.csproj`

- [ ] **Step 1: Add the EF Core packages**

Run:

```powershell
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Pomelo.EntityFrameworkCore.MySql
```

Working directory:

```text
BookStoreMvc
```

- [ ] **Step 2: Verify package references**

Run:

```powershell
Get-Content 'BookStoreMvc.csproj'
```

Expected: package references for `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Tools`, and `Pomelo.EntityFrameworkCore.MySql`

- [ ] **Step 3: Build after installing packages**

Run:

```powershell
dotnet build
```

Working directory:

```text
BookStoreMvc
```

Expected: `Build succeeded.`

- [ ] **Step 4: Commit**

```bash
git add BookStoreMvc/BookStoreMvc.csproj
git commit -m "chore: add ef core and mysql packages"
```

### Task 3: Create Entity Models and DbContext

**Files:**
- Create: `BookStoreMvc/Models/Category.cs`
- Create: `BookStoreMvc/Models/Book.cs`
- Create: `BookStoreMvc/Data/AppDbContext.cs`

- [ ] **Step 1: Create the `Category` model**

```csharp
using System.ComponentModel.DataAnnotations;

namespace BookStoreMvc.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
```

- [ ] **Step 2: Create the `Book` model**

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreMvc.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [StringLength(255)]
    public string? ImageUrl { get; set; }

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
```

- [ ] **Step 3: Create `AppDbContext`**

```csharp
using BookStoreMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreMvc.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
}
```

- [ ] **Step 4: Build to verify the models compile**

Run:

```powershell
dotnet build
```

Working directory:

```text
BookStoreMvc
```

Expected: `Build succeeded.`

- [ ] **Step 5: Commit**

```bash
git add BookStoreMvc/Models/Category.cs BookStoreMvc/Models/Book.cs BookStoreMvc/Data/AppDbContext.cs
git commit -m "feat: add book category models and dbcontext"
```

### Task 4: Configure MySQL and Seed Starter Categories

**Files:**
- Modify: `BookStoreMvc/Program.cs`
- Modify: `BookStoreMvc/appsettings.json`

- [ ] **Step 1: Configure the MySQL connection string**

Add this to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=BookStoreMvcDb;user=root;password=;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

- [ ] **Step 2: Register `AppDbContext` in `Program.cs`**

```csharp
using BookStoreMvc.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();
```

- [ ] **Step 3: Build to verify startup configuration**

Run:

```powershell
dotnet build
```

Working directory:

```text
BookStoreMvc
```

Expected: `Build succeeded.`

- [ ] **Step 4: Commit**

```bash
git add BookStoreMvc/Program.cs BookStoreMvc/appsettings.json
git commit -m "feat: configure mysql dbcontext"
```

### Task 5: Create the First Migration and Apply It

**Files:**
- Create: `BookStoreMvc/Migrations/`

- [ ] **Step 1: Create the initial migration**

Run:

```powershell
dotnet ef migrations add InitialCreate
```

Working directory:

```text
BookStoreMvc
```

Expected: migration files created under `Migrations`

- [ ] **Step 2: Apply the migration to MySQL**

Run:

```powershell
dotnet ef database update
```

Working directory:

```text
BookStoreMvc
```

Expected: database `BookStoreMvcDb` created and tables `Books` and `Categories` created in MySQL

- [ ] **Step 3: Verify the project still builds**

Run:

```powershell
dotnet build
```

Working directory:

```text
BookStoreMvc
```

Expected: `Build succeeded.`

- [ ] **Step 4: Commit**

```bash
git add BookStoreMvc/Migrations
git commit -m "feat: add initial ef core migration"
```

### Task 6: Implement the Books Controller

**Files:**
- Create: `BookStoreMvc/Controllers/BooksController.cs`

- [ ] **Step 1: Create the `BooksController` with CRUD actions**

```csharp
using BookStoreMvc.Data;
using BookStoreMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStoreMvc.Controllers;

public class BooksController : Controller
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _context.Books.Include(b => b.Category).ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var book = await _context.Books
            .Include(b => b.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (book == null) return NotFound();

        return View(book);
    }

    public IActionResult Create()
    {
        LoadCategories();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        LoadCategories(book.CategoryId);
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        LoadCategories(book.CategoryId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        LoadCategories(book.CategoryId);
        return View(book);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var book = await _context.Books
            .Include(b => b.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (book == null) return NotFound();

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private void LoadCategories(object? selectedCategory = null)
    {
        ViewBag.CategoryId = new SelectList(_context.Categories.ToList(), "Id", "Name", selectedCategory);
    }
}
```

- [ ] **Step 2: Build to verify the controller compiles**

Run:

```powershell
dotnet build
```

Working directory:

```text
BookStoreMvc
```

Expected: `Build succeeded.`

- [ ] **Step 3: Commit**

```bash
git add BookStoreMvc/Controllers/BooksController.cs
git commit -m "feat: add books controller"
```

### Task 7: Create Razor Views for Book CRUD

**Files:**
- Create: `BookStoreMvc/Views/Books/Index.cshtml`
- Create: `BookStoreMvc/Views/Books/Create.cshtml`
- Create: `BookStoreMvc/Views/Books/Edit.cshtml`
- Create: `BookStoreMvc/Views/Books/Details.cshtml`
- Create: `BookStoreMvc/Views/Books/Delete.cshtml`

- [ ] **Step 1: Create the `Index` view**

```cshtml
@model IEnumerable<BookStoreMvc.Models.Book>

@{
    ViewData["Title"] = "Books";
}

<h1>Books</h1>

<p>
    <a asp-action="Create" class="btn btn-primary">Create New</a>
</p>

<table class="table table-bordered">
    <thead>
        <tr>
            <th>Title</th>
            <th>Author</th>
            <th>Price</th>
            <th>Image</th>
            <th>Category</th>
            <th></th>
        </tr>
    </thead>
    <tbody>
    @foreach (var item in Model)
    {
        <tr>
            <td>@item.Title</td>
            <td>@item.Author</td>
            <td>@item.Price</td>
            <td>@item.ImageUrl</td>
            <td>@item.Category?.Name</td>
            <td>
                <a asp-action="Edit" asp-route-id="@item.Id">Edit</a> |
                <a asp-action="Details" asp-route-id="@item.Id">Details</a> |
                <a asp-action="Delete" asp-route-id="@item.Id">Delete</a>
            </td>
        </tr>
    }
    </tbody>
</table>
```

- [ ] **Step 2: Create the `Create` view**

```cshtml
@model BookStoreMvc.Models.Book

@{
    ViewData["Title"] = "Create Book";
}

<h1>Create Book</h1>

<form asp-action="Create" method="post">
    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

    <div class="mb-3">
        <label asp-for="Title" class="form-label"></label>
        <input asp-for="Title" class="form-control" />
        <span asp-validation-for="Title" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Author" class="form-label"></label>
        <input asp-for="Author" class="form-control" />
        <span asp-validation-for="Author" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Price" class="form-label"></label>
        <input asp-for="Price" class="form-control" />
        <span asp-validation-for="Price" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="ImageUrl" class="form-label"></label>
        <input asp-for="ImageUrl" class="form-control" />
        <span asp-validation-for="ImageUrl" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="CategoryId" class="form-label"></label>
        <select asp-for="CategoryId" class="form-select" asp-items="ViewBag.CategoryId"></select>
        <span asp-validation-for="CategoryId" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Save</button>
    <a asp-action="Index" class="btn btn-secondary">Back</a>
</form>

@section Scripts {
    @{
        await Html.RenderPartialAsync("_ValidationScriptsPartial");
    }
}
```

- [ ] **Step 3: Create the `Edit` view**

```cshtml
@model BookStoreMvc.Models.Book

@{
    ViewData["Title"] = "Edit Book";
}

<h1>Edit Book</h1>

<form asp-action="Edit" method="post">
    <input type="hidden" asp-for="Id" />
    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

    <div class="mb-3">
        <label asp-for="Title" class="form-label"></label>
        <input asp-for="Title" class="form-control" />
        <span asp-validation-for="Title" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Author" class="form-label"></label>
        <input asp-for="Author" class="form-control" />
        <span asp-validation-for="Author" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Price" class="form-label"></label>
        <input asp-for="Price" class="form-control" />
        <span asp-validation-for="Price" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="ImageUrl" class="form-label"></label>
        <input asp-for="ImageUrl" class="form-control" />
        <span asp-validation-for="ImageUrl" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="CategoryId" class="form-label"></label>
        <select asp-for="CategoryId" class="form-select" asp-items="ViewBag.CategoryId"></select>
        <span asp-validation-for="CategoryId" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Update</button>
    <a asp-action="Index" class="btn btn-secondary">Back</a>
</form>

@section Scripts {
    @{
        await Html.RenderPartialAsync("_ValidationScriptsPartial");
    }
}
```

- [ ] **Step 4: Create the `Details` view**

```cshtml
@model BookStoreMvc.Models.Book

@{
    ViewData["Title"] = "Book Details";
}

<h1>Book Details</h1>

<dl class="row">
    <dt class="col-sm-2">Title</dt>
    <dd class="col-sm-10">@Model.Title</dd>

    <dt class="col-sm-2">Author</dt>
    <dd class="col-sm-10">@Model.Author</dd>

    <dt class="col-sm-2">Price</dt>
    <dd class="col-sm-10">@Model.Price</dd>

    <dt class="col-sm-2">Image</dt>
    <dd class="col-sm-10">@Model.ImageUrl</dd>

    <dt class="col-sm-2">Category</dt>
    <dd class="col-sm-10">@Model.Category?.Name</dd>
</dl>

<a asp-action="Edit" asp-route-id="@Model.Id" class="btn btn-primary">Edit</a>
<a asp-action="Index" class="btn btn-secondary">Back</a>
```

- [ ] **Step 5: Create the `Delete` view**

```cshtml
@model BookStoreMvc.Models.Book

@{
    ViewData["Title"] = "Delete Book";
}

<h1>Delete Book</h1>

<h3>Are you sure you want to delete this book?</h3>

<dl class="row">
    <dt class="col-sm-2">Title</dt>
    <dd class="col-sm-10">@Model.Title</dd>

    <dt class="col-sm-2">Author</dt>
    <dd class="col-sm-10">@Model.Author</dd>

    <dt class="col-sm-2">Price</dt>
    <dd class="col-sm-10">@Model.Price</dd>

    <dt class="col-sm-2">Category</dt>
    <dd class="col-sm-10">@Model.Category?.Name</dd>
</dl>

<form asp-action="Delete" method="post">
    <input type="hidden" asp-for="Id" />
    <button type="submit" class="btn btn-danger">Delete</button>
    <a asp-action="Index" class="btn btn-secondary">Back</a>
</form>
```

- [ ] **Step 6: Build to verify all views and controller wiring**

Run:

```powershell
dotnet build
```

Working directory:

```text
BookStoreMvc
```

Expected: `Build succeeded.`

- [ ] **Step 7: Commit**

```bash
git add BookStoreMvc/Views/Books
git commit -m "feat: add book crud views"
```

### Task 8: Run the App and Manual Verification

**Files:**
- Modify: none

- [ ] **Step 1: Start the MVC application**

Run:

```powershell
dotnet run
```

Working directory:

```text
BookStoreMvc
```

Expected: application starts without runtime errors

- [ ] **Step 2: Verify the main flow manually**

Check:
- `/Books` loads
- create a category row directly in MySQL if needed
- create a book using the form
- edit the book
- open the details page
- delete the book

Expected: each CRUD page works correctly against MySQL

- [ ] **Step 3: Final commit**

```bash
git add BookStoreMvc
git commit -m "feat: complete simple mvc ef core mysql sample"
```
