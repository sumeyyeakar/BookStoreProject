using BookStoreMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using BookStoreMVC.Models;

namespace BookStoreMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            Console.WriteLine("Login API çağrıldı.");

            var response = await client.GetAsync($"/api/users/login?email={model.Email}&password={model.Password}");

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Giriş başarısız, status kod: " + response.StatusCode);
                ModelState.AddModelError("", "Email ya da şifre hatalı!");
                return View(model);
            }

            var user = await response.Content.ReadFromJsonAsync<User>();
            Console.WriteLine("Kullanıcı alındı: " + user.Email + " - Rol: " + user.Role);

            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("UserEmail", user.Email);

            Console.WriteLine("Yönlendirme yapılıyor: " + user.Role);

            if (user.Role == "Admin")
            {
                Console.WriteLine("Admin girişi yapıldı.");
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                Console.WriteLine("User girişi yapıldı.");
                return RedirectToAction("Index", "Books");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}