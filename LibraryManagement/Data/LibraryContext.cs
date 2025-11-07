using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Shelf> Shelves { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Borrow> Borrows { get; set; }
        public DbSet<BorrowDetail> BorrowDetails { get; set; }
        public DbSet<Violation> Violations { get; set; }
        public DbSet<ViolationDetail> ViolationDetails { get; set; }
        public DbSet<Book_Author> Book_Authors { get; set; }
        public DbSet<Book_Category> Book_Categories { get; set; }
        public DbSet<BorrowRequest> BorrowRequests { get; set; }
        public DbSet<BorrowRequestDetail> BorrowRequestDetails { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book_Author>()
                .HasKey(x => new { x.BookID, x.AuthorID });

            modelBuilder.Entity<Book_Category>()
                .HasKey(x => new { x.BookID, x.CategoryID });

            modelBuilder.Entity<BorrowDetail>()
                .HasKey(x => new { x.BorrowID, x.BookID });

            modelBuilder.Entity<ViolationDetail>()
                .HasKey(x => new { x.ViolationID, x.BookID });

            modelBuilder.Entity<BorrowRequestDetail>()
                .HasKey(x => new { x.RequestID, x.BookID });

            modelBuilder.Entity<Shelf>()
                .HasData(
                    new Shelf { ShelfID = 1, ShelfName = "Tầng 1 - Kệ 1" },
                    new Shelf { ShelfID = 2, ShelfName = "Tầng 1 - Kệ 2" },
                    new Shelf { ShelfID = 3, ShelfName = "Tầng 1 - Kệ 3" },
                    new Shelf { ShelfID = 4, ShelfName = "Tầng 1 - Kệ 4" },
                    new Shelf { ShelfID = 5, ShelfName = "Tầng 1 - Kệ 5" },
                    new Shelf { ShelfID = 6, ShelfName = "Tầng 1 - Kệ 6" },
                    new Shelf { ShelfID = 7, ShelfName = "Tầng 1 - Kệ 7" },
                    new Shelf { ShelfID = 8, ShelfName = "Tầng 1 - Kệ 8" },
                    new Shelf { ShelfID = 9, ShelfName = "Tầng 1 - Kệ 9" },
                    new Shelf { ShelfID = 10, ShelfName = "Tầng 1 - Kệ 10" },
                    new Shelf { ShelfID = 11, ShelfName = "Tầng 2 - Kệ 1" },
                    new Shelf { ShelfID = 12, ShelfName = "Tầng 2 - Kệ 2" },
                    new Shelf { ShelfID = 13, ShelfName = "Tầng 2 - Kệ 3" },
                    new Shelf { ShelfID = 14, ShelfName = "Tầng 2 - Kệ 4" },
                    new Shelf { ShelfID = 15, ShelfName = "Tầng 2 - Kệ 5" },
                    new Shelf { ShelfID = 16, ShelfName = "Tầng 2 - Kệ 6" },
                    new Shelf { ShelfID = 17, ShelfName = "Tầng 2 - Kệ 7" },
                    new Shelf { ShelfID = 18, ShelfName = "Tầng 2 - Kệ 8" },
                    new Shelf { ShelfID = 19, ShelfName = "Tầng 2 - Kệ 9" },
                    new Shelf { ShelfID = 20, ShelfName = "Tầng 2 - Kệ 10" },
                    new Shelf { ShelfID = 21, ShelfName = "Tầng 3 - Kệ 1" },
                    new Shelf { ShelfID = 22, ShelfName = "Tầng 3 - Kệ 2" },
                    new Shelf { ShelfID = 23, ShelfName = "Tầng 3 - Kệ 3" },
                    new Shelf { ShelfID = 24, ShelfName = "Tầng 3 - Kệ 4" },
                    new Shelf { ShelfID = 25, ShelfName = "Tầng 3 - Kệ 5" },
                    new Shelf { ShelfID = 26, ShelfName = "Tầng 3 - Kệ 6" },
                    new Shelf { ShelfID = 27, ShelfName = "Tầng 3 - Kệ 7" },
                    new Shelf { ShelfID = 28, ShelfName = "Tầng 3 - Kệ 8" },
                    new Shelf { ShelfID = 29, ShelfName = "Tầng 3 - Kệ 9" },
                    new Shelf { ShelfID = 30, ShelfName = "Tầng 3 - Kệ 10" }
                );
            modelBuilder.Entity<Publisher>()
                .HasData(
                    new Publisher { PublisherID = 1, PublisherName = "NXB Trẻ", Address = "Hà Nội" },
                    new Publisher { PublisherID = 2, PublisherName = "NXB Công Thương", Address = "Hà Nội" },
                    new Publisher { PublisherID = 3, PublisherName = "NXB Lao Động", Address = "Hà Nội" },
                    new Publisher { PublisherID = 4, PublisherName = "NXB Tổng Hợp TP.HCM", Address = "TP. Hồ Chí Minh" },
                    new Publisher { PublisherID = 5, PublisherName = "NXB Thế Giới", Address = "Hà Nội" },
                    new Publisher { PublisherID = 6, PublisherName = "NXB Văn Học", Address = "Hà Nội" }
                );
            modelBuilder.Entity<Category>()
                .HasData(
                    new Category { CategoryID = 1, CategoryName = "Phát triển bản thân" },
                    new Category { CategoryID = 2, CategoryName = "Kinh doanh" },
                    new Category { CategoryID = 3, CategoryName = "Kỹ năng" },
                    new Category { CategoryID = 4, CategoryName = "Bán hàng" },
                    new Category { CategoryID = 5, CategoryName = "Tâm lý học" },
                    new Category { CategoryID = 6, CategoryName = "Kỹ năng giao tiếp" },
                    new Category { CategoryID = 7, CategoryName = "Kỹ năng sống" },
                    new Category { CategoryID = 8, CategoryName = "Sáng tạo" },
                    new Category { CategoryID = 9, CategoryName = "Công nghệ" },
                    new Category { CategoryID = 10, CategoryName = "Tự truyện" },
                    new Category { CategoryID = 11, CategoryName = "Kinh tế chính trị" },
                    new Category { CategoryID = 12, CategoryName = "Truyện ngụ ngôn" }
                );
            modelBuilder.Entity<Author>()
                .HasData(
                    new Author { AuthorID = 1, AuthorName = "Zig Ziglar" },
                    new Author { AuthorID = 2, AuthorName = "Michael Wilkinson" },
                    new Author { AuthorID = 3, AuthorName = "David J. Lieberman" },
                    new Author { AuthorID = 4, AuthorName = "Camilo Cruz" },
                    new Author { AuthorID = 5, AuthorName = "Spencer Johnson" },
                    new Author { AuthorID = 6, AuthorName = "Dale Carnegie" },
                    new Author { AuthorID = 7, AuthorName = "Napoleon Hill" },
                    new Author { AuthorID = 8, AuthorName = "Dale Wilkinson" },
                    new Author { AuthorID = 9, AuthorName = "W. Clement Stone" },
                    new Author { AuthorID = 10, AuthorName = "Thomas L. Friedman" },
                    new Author { AuthorID = 11, AuthorName = "Bill Gates" },
                    new Author { AuthorID = 12, AuthorName = "David J. Schwartz" },
                    new Author { AuthorID = 13, AuthorName = "Austin Kleon" },
                    new Author { AuthorID = 14, AuthorName = "Ernie Carwile" }
                );
            modelBuilder.Entity<Account>()
                .HasData(
                    new Account { AccountID = 1, Username = "admin", PasswordHash = "8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918", Role = "Admin", IsActive = true },
                    new Account { AccountID = 2, Username = "reader", PasswordHash = "8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918", Role = "Reader", IsActive = true }
                );
            modelBuilder.Entity<Reader>()
                .HasData(
                    new Reader { ReaderID = 1, AccountID = 2, FullName = "Reader" , Avatar = "/uploads/avatars/default-avatar.png" }
                );
            modelBuilder.Entity<Book>()
                .HasData(
                    new Book { BookID = 1, Title = "Đắc Nhân Tâm", PublisherID = 1, ShelfID = 1, PublishYear = 2023, Quantity = 10, CoverImage = "/uploads/books/dacnhantam.jpg" },
                    new Book { BookID = 2, Title = "Quẳng gánh lo đi và vui sống", PublisherID = 1, ShelfID = 2, PublishYear = 2019, Quantity = 12, CoverImage = "/uploads/books/quangganhlodimavuisong.jpg" },
                    new Book { BookID = 3, Title = "Nghĩ giàu và làm giàu", PublisherID = 4, ShelfID = 3, PublishYear = 2020, Quantity = 10, CoverImage = "/uploads/books/nghigiauvalamgiau.jpg" },
                    new Book { BookID = 4, Title = "Ai lấy miếng pho mát của tôi?", PublisherID = 6, ShelfID = 6, PublishYear = 2021, Quantity = 9, CoverImage = "/uploads/books/ailaymiengphomatcuatoi.jpg" },
                    new Book { BookID = 5, Title = "Ngày xưa có một con bò", PublisherID = 3, ShelfID = 13, PublishYear = 2018, Quantity = 13, CoverImage = "/uploads/books/ngayxuaco1conbo.jpg" },
                    new Book { BookID = 6, Title = "Tư duy tích cực tạo thành công", PublisherID = 4, ShelfID = 8, PublishYear = 2020, Quantity = 12, CoverImage = "/uploads/books/tuduytichcuctaothanhcong.jpg" },
                    new Book { BookID = 7, Title = "Chiếc Lexus và cây Ô liu", PublisherID = 5, ShelfID = 14, PublishYear = 2023, Quantity = 10, CoverImage = "/uploads/books/chieclexusvacayoliu.jpg" },
                    new Book { BookID = 8, Title = "Chiến thắng con quỷ trong bạn", PublisherID = 6, ShelfID = 27, PublishYear = 2022, Quantity = 15, CoverImage = "/uploads/books/chienthangconquytrongban.jpg" },
                    new Book { BookID = 9, Title = "Con đường phía trước", PublisherID = 2, ShelfID = 15, PublishYear = 2020, Quantity = 16, CoverImage = "/uploads/books/conduongphiatruoc.jpg" },
                    new Book { BookID = 10, Title = "Dám nghĩ lớn", PublisherID = 6, ShelfID = 10, PublishYear = 2024, Quantity = 15, CoverImage = "/uploads/books/damnghilon.jpg" },
                    new Book { BookID = 11, Title = "Đánh cắp ý tưởng", PublisherID = 5, ShelfID = 16, PublishYear = 2024, Quantity = 14, CoverImage = "/uploads/books/danhcapytuong.jpg" },
                    new Book { BookID = 12, Title = "Dám chấp nhận", PublisherID = 2, ShelfID = 12, PublishYear = 2025, Quantity = 16, CoverImage = "/uploads/books/damchapnhan.jpg" },
                    new Book { BookID = 13, Title = "Đọc vị bất kì ai", PublisherID = 3, ShelfID = 28, PublishYear = 2019, Quantity = 10, CoverImage = "/uploads/books/docvibatkiai.jpg" },
                    new Book { BookID = 14, Title = "Đọc vị khách hàng", PublisherID = 4, ShelfID = 17, PublishYear = 2025, Quantity = 17, CoverImage = "/uploads/books/docvikhachhang.jpg" },
                    new Book { BookID = 15, Title = "Hẹn bạn trên đỉnh thành công", PublisherID = 6, ShelfID = 11, PublishYear = 2024, Quantity = 13, CoverImage = "/uploads/books/henbantrendinhthanhcong.jpg" }
                );
            modelBuilder.Entity<Book_Author>()
                .HasData(
                    new Book_Author { AuthorID = 1, BookID = 15 },
                    new Book_Author { AuthorID = 2, BookID = 14 },
                    new Book_Author { AuthorID = 3, BookID = 10 },
                    new Book_Author { AuthorID = 3, BookID = 13 },
                    new Book_Author { AuthorID = 4, BookID = 5 },
                    new Book_Author { AuthorID = 5, BookID = 4 },
                    new Book_Author { AuthorID = 6, BookID = 1 },
                    new Book_Author { AuthorID = 6, BookID = 2 },
                    new Book_Author { AuthorID = 7, BookID = 3 },
                    new Book_Author { AuthorID = 7, BookID = 6 },
                    new Book_Author { AuthorID = 7, BookID = 8 },
                    new Book_Author { AuthorID = 9, BookID = 6 },
                    new Book_Author { AuthorID = 10, BookID = 7 },
                    new Book_Author { AuthorID = 11, BookID = 9 },
                    new Book_Author { AuthorID = 13, BookID = 11 },
                    new Book_Author { AuthorID = 14, BookID = 12 }
                );
            modelBuilder.Entity<Book_Category>()
                .HasData(
                    new Book_Category { CategoryID = 1, BookID = 2 },
                    new Book_Category { CategoryID = 1, BookID = 3 },
                    new Book_Category { CategoryID = 1, BookID = 4 },
                    new Book_Category { CategoryID = 1, BookID = 5 },
                    new Book_Category { CategoryID = 1, BookID = 6 },
                    new Book_Category { CategoryID = 1, BookID = 8 },
                    new Book_Category { CategoryID = 1, BookID = 10 },
                    new Book_Category { CategoryID = 1, BookID = 11 },
                    new Book_Category { CategoryID = 1, BookID = 12 },
                    new Book_Category { CategoryID = 2, BookID = 3 },
                    new Book_Category { CategoryID = 2, BookID = 9 },
                    new Book_Category { CategoryID = 2, BookID = 14 },
                    new Book_Category { CategoryID = 2, BookID = 15 },
                    new Book_Category { CategoryID = 4, BookID = 14 },
                    new Book_Category { CategoryID = 5, BookID = 1 },
                    new Book_Category { CategoryID = 5, BookID = 2 },
                    new Book_Category { CategoryID = 5, BookID = 13 },
                    new Book_Category { CategoryID = 6, BookID = 1 },
                    new Book_Category { CategoryID = 6, BookID = 13 },
                    new Book_Category { CategoryID = 7, BookID = 15 },
                    new Book_Category { CategoryID = 8, BookID = 11 },
                    new Book_Category { CategoryID = 9, BookID = 9 },
                    new Book_Category { CategoryID = 11, BookID = 7 },
                    new Book_Category { CategoryID = 12, BookID = 4 },
                    new Book_Category { CategoryID = 12, BookID = 5 }
                );
        }
    }
}
