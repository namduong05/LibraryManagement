using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class BorrowRequest
    {
        [Key]
        public int RequestID { get; set; }
        [ForeignKey("Reader")]
        public int ReaderID { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        [Required]
        public string Status { get; set; } = "Pending"; // Pending, Approve, Reject
        public string? Note { get; set; }
        public Reader? Reader { get; set; }
        public ICollection<BorrowRequestDetail>? BorrowRequestDetails { get; set; }
    }
}
