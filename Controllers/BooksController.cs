using Microsoft.AspNetCore.Mvc;
using DigitalLibraryManager.Data;
using DigitalLibraryManager.Models;
using DigitalLibraryManager.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace DigitalLibraryManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // Helper to get the currently logged-in userId from JWT
        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
        {
            var books = await _context.Books.Include(b => b.BorrowedByUser).ToListAsync();

            return books.Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Year = book.Year,
                IsBorrowed = book.IsBorrowed,
                BorrowedByUserId = book.BorrowedByUserId,
                BorrowedByUserEmail = book.BorrowedByUser?.Email
            }).ToList();
        }

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] BookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Genre = dto.Genre,
                Year = dto.Year,
                IsBorrowed = false
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return Ok("Book added successfully");
        }

        [HttpPut("{id}/borrow")]
        public async Task<IActionResult> BorrowBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound("Book not found");

            if (book.IsBorrowed)
                return BadRequest("Book is already borrowed");

            book.IsBorrowed = true;
            book.BorrowedByUserId = GetUserId();

            await _context.SaveChangesAsync();
            return Ok("Book borrowed successfully");
        }

        [HttpPut("{id}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null || !book.IsBorrowed)
                return BadRequest("Invalid return attempt");

            if (book.BorrowedByUserId != GetUserId())
                return Forbid("You can't return a book you didn't borrow");

            book.IsBorrowed = false;
            book.BorrowedByUserId = null;

            await _context.SaveChangesAsync();
            return Ok("Book returned successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return Ok("Book deleted");
        }
    }
}
