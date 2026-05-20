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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Lập trình" },
            new Category { Id = 2, Name = "Cuộc sống" },
            new Category { Id = 3, Name = "Sức khỏe" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 101,
                Title = "Lập Trình Windows Form Và Web Form Với C#",
                Author = "Phạm Quang Hiển, Nguyễn Tất Bảo Thiện",
                Price = 150000,
                ImageUrl = "/images/books/lap-trinh-windows-form-web-form-csharp.jpg",
                CategoryId = 1
            },
            new Book
            {
                Id = 102,
                Title = "Lập Trình Với C#",
                Author = "Vũ Trọng Luật, Phạm Quang Huy, Phạm Quang Hiển",
                Price = 145000,
                ImageUrl = "/images/books/lap-trinh-voi-csharp.jpg",
                CategoryId = 1
            },
            new Book
            {
                Id = 103,
                Title = "Tuổi Trẻ Đáng Giá Bao Nhiêu?",
                Author = "Rosie Nguyễn",
                Price = 90000,
                ImageUrl = "/images/books/tuoi-tre-dang-gia-bao-nhieu.jpg",
                CategoryId = 2
            },
            new Book
            {
                Id = 104,
                Title = "Bức Xúc Không Làm Ta Vô Can",
                Author = "Đặng Hoàng Giang",
                Price = 113000,
                ImageUrl = "/images/books/buc-xuc-khong-lam-ta-vo-can.jpg",
                CategoryId = 2
            },
            new Book
            {
                Id = 105,
                Title = "Viết Cho Các Bà Mẹ Sinh Con Đầu Lòng",
                Author = "Đỗ Hồng Ngọc",
                Price = 120000,
                ImageUrl = "/images/books/viet-cho-cac-ba-me-sinh-con-dau-long.jpg",
                CategoryId = 3
            }
        );
    }
}
