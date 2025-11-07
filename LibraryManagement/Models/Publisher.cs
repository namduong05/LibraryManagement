using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Publisher
    {
        [Key]
        public int PublisherID { get; set; }

        [Required, StringLength(150)]
        public string PublisherName { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        // Quan hệ 1 - N: Một NXB có nhiều sách
        public ICollection<Book>? Books { get; set; }
    }
}
