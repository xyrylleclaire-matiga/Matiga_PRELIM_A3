namespace Matiga_PRELIM_A3.Models
{
    public class Library
    {
        public string Location { get; set; }
        public List<Book> ListOfBooks { get; set; } = [];
    }

    public class LibraryViewModel
    {
        public Library Library { get; set; }
        public User User { get; set; }
    }

}
