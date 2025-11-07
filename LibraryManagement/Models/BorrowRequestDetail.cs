using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class BorrowRequestDetail
    {
        [ForeignKey("BorrowRequest")]
        public int RequestID { get; set; }
        [ForeignKey("Book")]
        public int BookID { get; set; }
        public int Quantity { get; set; } = 1;
        public BorrowRequest? BorrowRequest { get; set; }
        public Book? Book { get; set; }

    }
}
