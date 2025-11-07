using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Reader
    {
        [Key]
        public int ReaderID { get; set; }
        public int AccountID { get; set; }

        [Required]
        public string FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Avatar { get; set; }

        public Account? Account { get; set; }
        public ICollection<Borrow>? Borrows { get; set; }
        public ICollection<Violation>? Violations { get; set; }
    }
}
