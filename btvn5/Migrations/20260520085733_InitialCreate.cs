using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace btvn5.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Book",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Book_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Cuộc sống" },
                    { 2, "Lập trình" },
                    { 3, "Sức khỏe" },
                    { 4, "Kinh doanh" }
                });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "CategoryId", "Description", "Image", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "Nguyễn An", 1, "Một cuốn sách nhỏ giúp bạn sắp xếp lại nhịp sống: bớt vội vàng, nhiều bình an, và biết yêu những điều giản dị.", "/images/book-life-1.svg", 61000m, "Cuộc Sống Nhẹ Tênh" },
                    { 2, "Hà Dĩ", 1, "Những câu chuyện ngắn, ấm và thật. Đọc chậm, để thấy mình trong đó.", "/images/book-life-2.svg", 110000m, "Rất Giống Cuộc Đời" },
                    { 3, "Trần Minh", 2, "Học Java theo lộ trình rõ ràng: OOP, Collections, Stream, và best practices để làm dự án thực tế.", "/images/book-code-1.svg", 189000m, "Java Căn Bản Đến Nâng Cao" },
                    { 4, "Lê Phương", 2, "Nguyên tắc bố cục, màu sắc, typography và UI components để dựng layout đẹp, dễ đọc và thân thiện.", "/images/book-code-2.svg", 149000m, "Web Design Tối Giản" },
                    { 5, "Bác sĩ Nam", 3, "Tối ưu thói quen ăn uống và giấc ngủ: đơn giản, thực hành được, dựa trên kiến thức khoa học phổ thông.", "/images/book-health-1.svg", 99000m, "Ăn Ngủ Khoa Học" },
                    { 6, "Phạm Linh", 4, "Từ quản lý chi tiêu đến lập quỹ dự phòng và đầu tư cơ bản. Một hệ thống dễ áp dụng cho người mới.", "/images/book-biz-1.svg", 125000m, "Kỷ Luật Tài Chính Cá Nhân" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Book_CategoryId",
                table: "Book",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Book");

            migrationBuilder.DropTable(
                name: "Category");
        }
    }
}
