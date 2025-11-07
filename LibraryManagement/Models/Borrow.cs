using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Borrow
    {
        [Key]
        public int BorrowID { get; set; }
        public int ReaderID { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public DateTime? ActualReturnDate { get; set; }
        public string Status { get; set; } // "Đang mượn", "Đã trả", "Quá hạn"

        public Reader? Reader { get; set; }
        public ICollection<BorrowDetail>? BorrowDetails { get; set; }
    }
}