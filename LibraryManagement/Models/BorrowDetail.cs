namespace LibraryManagement.Models
{
    public class BorrowDetail
    {
        public int BorrowID { get; set; }
        public int BookID { get; set; }
        public int Quantity { get; set; }

        public Borrow? Borrow { get; set; }
        public Book? Book { get; set; }
    }
}
