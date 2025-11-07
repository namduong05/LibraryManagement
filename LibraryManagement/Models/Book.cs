using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public int? PublisherID { get; set; }
        public int? ShelfID { get; set; }

        public int PublishYear { get; set; }
        public int Quantity { get; set; }
        public string? CoverImage { get; set; }

        // Navigation
        public Publisher? Publisher { get; set; }
        public Shelf? Shelf { get; set; }
        public ICollection<Book_Author>? Book_Authors { get; set; }
        public ICollection<Book_Category>? Book_Categories { get; set; }
        public ICollection<BorrowDetail>? BorrowDetails { get; set; }
        public ICollection<ViolationDetail>? ViolationDetails { get; set; }
    }
}
