using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStoreMvc.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceSampleBooksWithRealVietnameseTitles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "Author", "ImageUrl", "Price", "Title" },
                values: new object[] { "Phạm Quang Hiển, Nguyễn Tất Bảo Thiện", "/images/books/lap-trinh-windows-form-web-form-csharp.jpg", 150000m, "Lập Trình Windows Form Và Web Form Với C#" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "Author", "ImageUrl", "Price", "Title" },
                values: new object[] { "Vũ Trọng Luật, Phạm Quang Huy, Phạm Quang Hiển", "/images/books/lap-trinh-voi-csharp.jpg", 145000m, "Lập Trình Với C#" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "Author", "ImageUrl", "Price", "Title" },
                values: new object[] { "Rosie Nguyễn", "/images/books/tuoi-tre-dang-gia-bao-nhieu.jpg", 90000m, "Tuổi Trẻ Đáng Giá Bao Nhiêu?" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "Author", "CategoryId", "ImageUrl", "Price", "Title" },
                values: new object[] { "Đặng Hoàng Giang", 2, "/images/books/buc-xuc-khong-lam-ta-vo-can.jpg", 113000m, "Bức Xúc Không Làm Ta Vô Can" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CategoryId", "ImageUrl", "Price", "Title" },
                values: new object[] { 105, "Đỗ Hồng Ngọc", 3, "/images/books/viet-cho-cac-ba-me-sinh-con-dau-long.jpg", 120000m, "Viết Cho Các Bà Mẹ Sinh Con Đầu Lòng" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "Author", "ImageUrl", "Price", "Title" },
                values: new object[] { "Nguyen Van A", "/images/book-csharp.jpg", 120000m, "Lap Trinh C# Co Ban" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "Author", "ImageUrl", "Price", "Title" },
                values: new object[] { "Tran Thi B", "/images/book-aspnet.jpg", 150000m, "ASP.NET Core MVC" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "Author", "ImageUrl", "Price", "Title" },
                values: new object[] { "Le Van C", "/images/book-life.jpg", 98000m, "Song Tich Cuc Moi Ngay" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "Author", "CategoryId", "ImageUrl", "Price", "Title" },
                values: new object[] { "Pham Thi D", 3, "/images/book-health.jpg", 110000m, "Cham Soc Suc Khoe Gia Dinh" });
        }
    }
}
