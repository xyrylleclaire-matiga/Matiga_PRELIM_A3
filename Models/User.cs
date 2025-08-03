using System.Reflection.Metadata;

namespace Matiga_PRELIM_A3.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public List<string> BorrowedBooks { get; set; }

    }
}
