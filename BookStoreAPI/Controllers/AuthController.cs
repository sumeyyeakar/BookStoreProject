using Microsoft.AspNetCore.Mvc;
using BookStoreAPI.Models;

namespace BookStoreAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly List<User> _users = new()
        {
            new User { Id = 1, Email = "admin@site.com", Password = "1234", Role = "Admin", FullName = "Admin Kullanıcısı" },
            new User { Id = 2, Email = "user@site.com", Password = "1234", Role = "User", FullName = "Normal Kullanıcı" }
        };

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginViewModel model)
        {
            var user = _users.FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);
            if (user == null)
                return Unauthorized();

            return Ok(user);
        }
    }
}