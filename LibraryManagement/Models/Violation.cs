namespace LibraryManagement.Models
{
    public class Violation
    {
        public int ViolationID { get; set; }
        public int ReaderID { get; set; }
        public DateTime ViolationDate { get; set; }
        public decimal TotalFine { get; set; }
        public string? Note { get; set; }
        public string Status { get; set; } = "Chưa xử lý";

        public Reader Reader { get; set; }
        public ICollection<ViolationDetail> ViolationDetails { get; set; }
    }
}