namespace DigitalLibraryManager.DTOs
{
    public class BookDto
    {
        public int? Id { get; set; }  // Optional for POST, required for GET/PUT
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsBorrowed { get; set; } = false;
        public int? BorrowedByUserId { get; set; }
        public string? BorrowedByUserEmail { get; set; }  // Optional for display
    }
}
