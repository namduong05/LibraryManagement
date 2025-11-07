namespace LibraryManagement.Models
{
    public class Book_Author
    {
        public int BookID { get; set; }
        public int AuthorID { get; set; }

        public Book? Book { get; set; }
        public Author? Author { get; set; }
    }
}
