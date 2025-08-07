using Microsoft.AspNetCore.Mvc;
using BookStoreAPI.Models;
using BookStoreAPI.Data;
using System;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("bycategory/{categoryId}")]
        public IActionResult GetBooksByCategory(int categoryId)
        {
            var books = _context.Books
                .Where(b => b.CategoryId == categoryId)
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.Price,
                    b.ImageUrl,
                    CategoryName = b.Category.Name
                })
                .ToList();

            return Ok(books);
        }
        [HttpGet()]
        public IActionResult GetAllBooks()
        {
            var books = _context.Books
                .Include(b => b.Category) 
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.Price,
                    b.ImageUrl,
                    CategoryName = b.Category.Name
                })
                .ToList();

            return Ok(books);
        }
        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _context.Books
                .Include(b => b.Category)
                .Where(b => b.Id == id)
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.Price,
                    b.ImageUrl,
                    b.CategoryId,
                    CategoryName = b.Category.Name
                })
                .FirstOrDefault();

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public IActionResult AddBook([FromBody] Book book)
        {
          
            if (string.IsNullOrWhiteSpace(book.CategoryName))
                book.CategoryName = "Genel";

            if (string.IsNullOrWhiteSpace(book.ImageUrl))
                book.ImageUrl = "https://via.placeholder.com/150";

            _context.Books.Add(book);
            _context.SaveChanges();
            return Ok(book);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, [FromBody] Book book)
        {
            var existingBook = _context.Books.Find(id);
            if (existingBook == null)
                return NotFound();

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.CategoryId = book.CategoryId;
            existingBook.ImageUrl = book.ImageUrl; 

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
                return NotFound();

            
            var favs = _context.Favorites.Where(f => f.BookId == id).ToList();
            _context.Favorites.RemoveRange(favs);

       
            _context.Books.Remove(book);
            _context.SaveChanges();

            return Ok();
        }
    }
    }
