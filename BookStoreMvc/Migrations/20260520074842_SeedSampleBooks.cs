using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookStoreMvc.Migrations
{
    /// <inheritdoc />
    public partial class SeedSampleBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CategoryId", "ImageUrl", "Price", "Title" },
                values: new object[,]
                {
                    { 101, "Nguyen Van A", 1, "/images/book-csharp.jpg", 120000m, "Lap Trinh C# Co Ban" },
                    { 102, "Tran Thi B", 1, "/images/book-aspnet.jpg", 150000m, "ASP.NET Core MVC" },
                    { 103, "Le Van C", 2, "/images/book-life.jpg", 98000m, "Song Tich Cuc Moi Ngay" },
                    { 104, "Pham Thi D", 3, "/images/book-health.jpg", 110000m, "Cham Soc Suc Khoe Gia Dinh" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 104);
        }
    }
}
