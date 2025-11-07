using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    AccountID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.AccountID);
                });

            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    AuthorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.AuthorID);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryID);
                });

            migrationBuilder.CreateTable(
                name: "Publishers",
                columns: table => new
                {
                    PublisherID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PublisherName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publishers", x => x.PublisherID);
                });

            migrationBuilder.CreateTable(
                name: "Shelves",
                columns: table => new
                {
                    ShelfID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShelfName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shelves", x => x.ShelfID);
                });

            migrationBuilder.CreateTable(
                name: "Readers",
                columns: table => new
                {
                    ReaderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Avatar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Readers", x => x.ReaderID);
                    table.ForeignKey(
                        name: "FK_Readers_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "AccountID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BookID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PublisherID = table.Column<int>(type: "int", nullable: true),
                    ShelfID = table.Column<int>(type: "int", nullable: true),
                    PublishYear = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CoverImage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.BookID);
                    table.ForeignKey(
                        name: "FK_Books_Publishers_PublisherID",
                        column: x => x.PublisherID,
                        principalTable: "Publishers",
                        principalColumn: "PublisherID");
                    table.ForeignKey(
                        name: "FK_Books_Shelves_ShelfID",
                        column: x => x.ShelfID,
                        principalTable: "Shelves",
                        principalColumn: "ShelfID");
                });

            migrationBuilder.CreateTable(
                name: "BorrowRequests",
                columns: table => new
                {
                    RequestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReaderID = table.Column<int>(type: "int", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowRequests", x => x.RequestID);
                    table.ForeignKey(
                        name: "FK_BorrowRequests_Readers_ReaderID",
                        column: x => x.ReaderID,
                        principalTable: "Readers",
                        principalColumn: "ReaderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Borrows",
                columns: table => new
                {
                    BorrowID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReaderID = table.Column<int>(type: "int", nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Borrows", x => x.BorrowID);
                    table.ForeignKey(
                        name: "FK_Borrows_Readers_ReaderID",
                        column: x => x.ReaderID,
                        principalTable: "Readers",
                        principalColumn: "ReaderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Violations",
                columns: table => new
                {
                    ViolationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReaderID = table.Column<int>(type: "int", nullable: false),
                    ViolationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalFine = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Violations", x => x.ViolationID);
                    table.ForeignKey(
                        name: "FK_Violations_Readers_ReaderID",
                        column: x => x.ReaderID,
                        principalTable: "Readers",
                        principalColumn: "ReaderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Book_Authors",
                columns: table => new
                {
                    BookID = table.Column<int>(type: "int", nullable: false),
                    AuthorID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book_Authors", x => new { x.BookID, x.AuthorID });
                    table.ForeignKey(
                        name: "FK_Book_Authors_Authors_AuthorID",
                        column: x => x.AuthorID,
                        principalTable: "Authors",
                        principalColumn: "AuthorID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Book_Authors_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Book_Categories",
                columns: table => new
                {
                    BookID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book_Categories", x => new { x.BookID, x.CategoryID });
                    table.ForeignKey(
                        name: "FK_Book_Categories_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Book_Categories_Categories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "CategoryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BorrowRequestDetails",
                columns: table => new
                {
                    RequestID = table.Column<int>(type: "int", nullable: false),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowRequestDetails", x => new { x.RequestID, x.BookID });
                    table.ForeignKey(
                        name: "FK_BorrowRequestDetails_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BorrowRequestDetails_BorrowRequests_RequestID",
                        column: x => x.RequestID,
                        principalTable: "BorrowRequests",
                        principalColumn: "RequestID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BorrowDetails",
                columns: table => new
                {
                    BorrowID = table.Column<int>(type: "int", nullable: false),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowDetails", x => new { x.BorrowID, x.BookID });
                    table.ForeignKey(
                        name: "FK_BorrowDetails_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BorrowDetails_Borrows_BorrowID",
                        column: x => x.BorrowID,
                        principalTable: "Borrows",
                        principalColumn: "BorrowID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ViolationDetails",
                columns: table => new
                {
                    ViolationID = table.Column<int>(type: "int", nullable: false),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FineAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViolationDetails", x => new { x.ViolationID, x.BookID });
                    table.ForeignKey(
                        name: "FK_ViolationDetails_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ViolationDetails_Violations_ViolationID",
                        column: x => x.ViolationID,
                        principalTable: "Violations",
                        principalColumn: "ViolationID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "AccountID", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, true, "8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918", "Admin", "admin" },
                    { 2, true, "8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918", "Reader", "reader" }
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "AuthorID", "AuthorName" },
                values: new object[,]
                {
                    { 1, "Zig Ziglar" },
                    { 2, "Michael Wilkinson" },
                    { 3, "David J. Lieberman" },
                    { 4, "Camilo Cruz" },
                    { 5, "Spencer Johnson" },
                    { 6, "Dale Carnegie" },
                    { 7, "Napoleon Hill" },
                    { 8, "Dale Wilkinson" },
                    { 9, "W. Clement Stone" },
                    { 10, "Thomas L. Friedman" },
                    { 11, "Bill Gates" },
                    { 12, "David J. Schwartz" },
                    { 13, "Austin Kleon" },
                    { 14, "Ernie Carwile" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryID", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Phát triển bản thân" },
                    { 2, "Kinh doanh" },
                    { 3, "Kỹ năng" },
                    { 4, "Bán hàng" },
                    { 5, "Tâm lý học" },
                    { 6, "Kỹ năng giao tiếp" },
                    { 7, "Kỹ năng sống" },
                    { 8, "Sáng tạo" },
                    { 9, "Công nghệ" },
                    { 10, "Tự truyện" },
                    { 11, "Kinh tế chính trị" },
                    { 12, "Truyện ngụ ngôn" }
                });

            migrationBuilder.InsertData(
                table: "Publishers",
                columns: new[] { "PublisherID", "Address", "Phone", "PublisherName" },
                values: new object[,]
                {
                    { 1, "Hà Nội", null, "NXB Trẻ" },
                    { 2, "Hà Nội", null, "NXB Công Thương" },
                    { 3, "Hà Nội", null, "NXB Lao Động" },
                    { 4, "TP. Hồ Chí Minh", null, "NXB Tổng Hợp TP.HCM" },
                    { 5, "Hà Nội", null, "NXB Thế Giới" },
                    { 6, "Hà Nội", null, "NXB Văn Học" }
                });

            migrationBuilder.InsertData(
                table: "Shelves",
                columns: new[] { "ShelfID", "Location", "ShelfName" },
                values: new object[,]
                {
                    { 1, null, "Tầng 1 - Kệ 1" },
                    { 2, null, "Tầng 1 - Kệ 2" },
                    { 3, null, "Tầng 1 - Kệ 3" },
                    { 4, null, "Tầng 1 - Kệ 4" },
                    { 5, null, "Tầng 1 - Kệ 5" },
                    { 6, null, "Tầng 1 - Kệ 6" },
                    { 7, null, "Tầng 1 - Kệ 7" },
                    { 8, null, "Tầng 1 - Kệ 8" },
                    { 9, null, "Tầng 1 - Kệ 9" },
                    { 10, null, "Tầng 1 - Kệ 10" },
                    { 11, null, "Tầng 2 - Kệ 1" },
                    { 12, null, "Tầng 2 - Kệ 2" },
                    { 13, null, "Tầng 2 - Kệ 3" },
                    { 14, null, "Tầng 2 - Kệ 4" },
                    { 15, null, "Tầng 2 - Kệ 5" },
                    { 16, null, "Tầng 2 - Kệ 6" },
                    { 17, null, "Tầng 2 - Kệ 7" },
                    { 18, null, "Tầng 2 - Kệ 8" },
                    { 19, null, "Tầng 2 - Kệ 9" },
                    { 20, null, "Tầng 2 - Kệ 10" },
                    { 21, null, "Tầng 3 - Kệ 1" },
                    { 22, null, "Tầng 3 - Kệ 2" },
                    { 23, null, "Tầng 3 - Kệ 3" },
                    { 24, null, "Tầng 3 - Kệ 4" },
                    { 25, null, "Tầng 3 - Kệ 5" },
                    { 26, null, "Tầng 3 - Kệ 6" },
                    { 27, null, "Tầng 3 - Kệ 7" },
                    { 28, null, "Tầng 3 - Kệ 8" },
                    { 29, null, "Tầng 3 - Kệ 9" },
                    { 30, null, "Tầng 3 - Kệ 10" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookID", "CoverImage", "PublishYear", "PublisherID", "Quantity", "ShelfID", "Title" },
                values: new object[,]
                {
                    { 1, "/uploads/books/dacnhantam.jpg", 2023, 1, 10, 1, "Đắc Nhân Tâm" },
                    { 2, "/uploads/books/quangganhlodimavuisong.jpg", 2019, 1, 12, 2, "Quẳng gánh lo đi và vui sống" },
                    { 3, "/uploads/books/nghigiauvalamgiau.jpg", 2020, 4, 10, 3, "Nghĩ giàu và làm giàu" },
                    { 4, "/uploads/books/ailaymiengphomatcuatoi.jpg", 2021, 6, 9, 6, "Ai lấy miếng pho mát của tôi?" },
                    { 5, "/uploads/books/ngayxuaco1conbo.jpg", 2018, 3, 13, 13, "Ngày xưa có một con bò" },
                    { 6, "/uploads/books/tuduytichcuctaothanhcong.jpg", 2020, 4, 12, 8, "Tư duy tích cực tạo thành công" },
                    { 7, "/uploads/books/chieclexusvacayoliu.jpg", 2023, 5, 10, 14, "Chiếc Lexus và cây Ô liu" },
                    { 8, "/uploads/books/chienthangconquytrongban.jpg", 2022, 6, 15, 27, "Chiến thắng con quỷ trong bạn" },
                    { 9, "/uploads/books/conduongphiatruoc.jpg", 2020, 2, 16, 15, "Con đường phía trước" },
                    { 10, "/uploads/books/damnghilon.jpg", 2024, 6, 15, 10, "Dám nghĩ lớn" },
                    { 11, "/uploads/books/danhcapytuong.jpg", 2024, 5, 14, 16, "Đánh cắp ý tưởng" },
                    { 12, "/uploads/books/damchapnhan.jpg", 2025, 2, 16, 12, "Dám chấp nhận" },
                    { 13, "/uploads/books/docvibatkiai.jpg", 2019, 3, 10, 28, "Đọc vị bất kì ai" },
                    { 14, "/uploads/books/docvikhachhang.jpg", 2025, 4, 17, 17, "Đọc vị khách hàng" },
                    { 15, "/uploads/books/henbantrendinhthanhcong.jpg", 2024, 6, 13, 11, "Hẹn bạn trên đỉnh thành công" }
                });

            migrationBuilder.InsertData(
                table: "Readers",
                columns: new[] { "ReaderID", "AccountID", "Address", "Avatar", "Email", "FullName", "Phone" },
                values: new object[] { 1, 2, null, "/uploads/avatars/default-avatar.png", null, "Reader", null });

            migrationBuilder.InsertData(
                table: "Book_Authors",
                columns: new[] { "AuthorID", "BookID" },
                values: new object[,]
                {
                    { 6, 1 },
                    { 6, 2 },
                    { 7, 3 },
                    { 5, 4 },
                    { 4, 5 },
                    { 7, 6 },
                    { 9, 6 },
                    { 10, 7 },
                    { 7, 8 },
                    { 11, 9 },
                    { 3, 10 },
                    { 13, 11 },
                    { 14, 12 },
                    { 3, 13 },
                    { 2, 14 },
                    { 1, 15 }
                });

            migrationBuilder.InsertData(
                table: "Book_Categories",
                columns: new[] { "BookID", "CategoryID" },
                values: new object[,]
                {
                    { 1, 5 },
                    { 1, 6 },
                    { 2, 1 },
                    { 2, 5 },
                    { 3, 1 },
                    { 3, 2 },
                    { 4, 1 },
                    { 4, 12 },
                    { 5, 1 },
                    { 5, 12 },
                    { 6, 1 },
                    { 7, 11 },
                    { 8, 1 },
                    { 9, 2 },
                    { 9, 9 },
                    { 10, 1 },
                    { 11, 1 },
                    { 11, 8 },
                    { 12, 1 },
                    { 13, 5 },
                    { 13, 6 },
                    { 14, 2 },
                    { 14, 4 },
                    { 15, 2 },
                    { 15, 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Book_Authors_AuthorID",
                table: "Book_Authors",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_Book_Categories_CategoryID",
                table: "Book_Categories",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Books_PublisherID",
                table: "Books",
                column: "PublisherID");

            migrationBuilder.CreateIndex(
                name: "IX_Books_ShelfID",
                table: "Books",
                column: "ShelfID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowDetails_BookID",
                table: "BorrowDetails",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequestDetails_BookID",
                table: "BorrowRequestDetails",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequests_ReaderID",
                table: "BorrowRequests",
                column: "ReaderID");

            migrationBuilder.CreateIndex(
                name: "IX_Borrows_ReaderID",
                table: "Borrows",
                column: "ReaderID");

            migrationBuilder.CreateIndex(
                name: "IX_Readers_AccountID",
                table: "Readers",
                column: "AccountID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ViolationDetails_BookID",
                table: "ViolationDetails",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_Violations_ReaderID",
                table: "Violations",
                column: "ReaderID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Book_Authors");

            migrationBuilder.DropTable(
                name: "Book_Categories");

            migrationBuilder.DropTable(
                name: "BorrowDetails");

            migrationBuilder.DropTable(
                name: "BorrowRequestDetails");

            migrationBuilder.DropTable(
                name: "ViolationDetails");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Borrows");

            migrationBuilder.DropTable(
                name: "BorrowRequests");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Violations");

            migrationBuilder.DropTable(
                name: "Publishers");

            migrationBuilder.DropTable(
                name: "Shelves");

            migrationBuilder.DropTable(
                name: "Readers");

            migrationBuilder.DropTable(
                name: "Accounts");
        }
    }
}
