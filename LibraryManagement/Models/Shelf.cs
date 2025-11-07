using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Shelf
    {
        [Key]
        public int ShelfID { get; set; }

        [Required, StringLength(50)]
        public string ShelfName { get; set; } // Ví dụ: “A1”, “Tầng 2 – Kệ 3”

        [StringLength(100)]
        public string? Location { get; set; } // Mô tả vị trí cụ thể trong thư viện

        // Quan hệ 1 - N: Một kệ chứa nhiều sách
        public ICollection<Book>? Books { get; set; }
    }
}
