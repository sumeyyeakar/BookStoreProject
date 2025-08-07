using BookStoreAPI.Data;
using BookStoreAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoritesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoritesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddFavorite([FromBody] Favorite favorite)
        {
            // Ek güvenlik: kitap var mı?
            var bookExists = _context.Books.Any(b => b.Id == favorite.BookId);
            if (!bookExists)
                return BadRequest("Geçersiz BookId: Böyle bir kitap yok.");

            //  kullanıcı varsa
            var userExists = _context.Users.Any(u => u.Id == favorite.UserId);
            if (!userExists)
                return BadRequest("Geçersiz UserId: Böyle bir kullanıcı yok.");

            _context.Favorites.Add(favorite);
            _context.SaveChanges();
            return Ok(favorite);
        }

        [HttpGet]
        public IActionResult GetFavorites()
        {
            var favorites = _context.Favorites
                .Select(f => new
                {
                    f.Id,
                    f.BookId,
                    f.UserId,
                    BookTitle=f.Book.Title,
                }).ToList();

            return Ok(favorites);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteFavorite(int id)
        {
            var favorite = _context.Favorites.FirstOrDefault(f => f.Id == id);
            if (favorite == null)
                return NotFound();

            _context.Favorites.Remove(favorite);
            _context.SaveChanges();

            return Ok(new { message = "Favori kaldırıldı." });
        }
    }
}