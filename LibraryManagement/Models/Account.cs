using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Account
    {
        [Key]
        public int AccountID { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // "Admin" hoặc "Reader"

        public bool IsActive { get; set; } = true;
        public Reader? Reader { get; set; }
    }
}
