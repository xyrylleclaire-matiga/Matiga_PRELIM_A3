using Matiga_PRELIM_A3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Matiga_PRELIM_A3.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {
            var library = new Library();
            library.ListOfBooks.Add(NewMethod("Harry Potter and the Sorcerers Stone", "Joanne Kathleen Rowling", 1, Genre.Fantasy, new DateTime(2025, 8, 1), null));
            library.ListOfBooks.Add(NewMethod("Sands of Time", "Jonah Mae Pacala", 2, Genre.Romance, new DateTime(2025, 8, 1), null));
            library.ListOfBooks.Add(NewMethod("Carancal", "Dean Fansler", 3, Genre.Kids, new DateTime(2025, 8, 3), null));
            library.ListOfBooks.Add(NewMethod("Rapunzel", "Jacob and Wilhelm Grimm", 4, Genre.Kids, new DateTime(2025, 8, 4), null));
            library.ListOfBooks.Add(NewMethod("Percy Jackson and the Olympians", "Rick Riordan", 5, Genre.Fantasy, new DateTime(2025, 8, 4), null));
            library.ListOfBooks.Add(NewMethod("Frankestein", "Mary Shelley", 6, Genre.SciFi , new DateTime(2025, 8, 4), null));

            var user = new User
            {
                Username = "Shoyou Matiga",
                Email = "shoyoumatiga@gmail.com",
                BorrowedBooks = library.ListOfBooks.Select(b => b.Title).ToList()
           
            };


            var libraryViewModel = new LibraryViewModel
            {
                Library = library,
                User = user
            };

            return View(libraryViewModel);
        }

            




        private static Book NewMethod(string title, string authorname, int authorid, Genre genre, DateTime? dateborrowed, DateTime? datereturned)
        {
            return new Book
            {
                Title = title,
                Author = new Author
                {
                    AuthorID = authorid,
                    AuthorName = authorname,
                },
                genre = genre,
                DateBorrowed = dateborrowed,
                DateReturned = datereturned

            };

        }
    }
}
