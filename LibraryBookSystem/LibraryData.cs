using System.Collections.Generic;

namespace LibraryBookSystem
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

    public static class LibraryData
    {
        public static List<Book> Books = new List<Book>();
    }
}
