namespace DigitalLibraryManager.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsBorrowed { get; set; } = false;

        public int? BorrowedByUserId { get; set; }
        public User? BorrowedByUser { get; set; }
    }
}
