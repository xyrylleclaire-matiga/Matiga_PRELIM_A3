namespace Matiga_PRELIM_A3.Models
{
    public class Book
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public Author Author { get; set; }
        public Genre genre { get; set; }
        public DateTime? DateBorrowed { get; set; }
        public DateTime? DateReturned { get; set; }
    }


    public enum Genre { 
        Fiction,
        Kids,
        NonFiction,
        Horror,
        Fantasy,
        SciFi,
        Action,
        Romance
    }
    
}
