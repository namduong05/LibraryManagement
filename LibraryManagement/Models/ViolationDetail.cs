namespace LibraryManagement.Models
{
    public class ViolationDetail
    {
        public int ViolationID { get; set; }
        public int BookID { get; set; }
        public string Description { get; set; }  // mô tả vi phạm
        public decimal FineAmount { get; set; }  // tiền phạt

        public Violation Violation { get; set; }
        public Book Book { get; set; }
    }
}
