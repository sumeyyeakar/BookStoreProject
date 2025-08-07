using BookStoreMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace BookStoreMVC.Controllers
{
    public class CartController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CartController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<BookViewModel>()
                : JsonConvert.DeserializeObject<List<BookViewModel>>(cartJson);

            var totalPrice = cart.Sum(x => x.Price);
            ViewBag.TotalPrice = totalPrice.ToString("0.00");

            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int bookId)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync($"/api/books/{bookId}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kitap sepete eklenemedi.";
                return RedirectToAction("Index", "Books");
            }

            var content = await response.Content.ReadAsStringAsync();
            var book = JsonConvert.DeserializeObject<BookViewModel>(content);

            var cartJson = HttpContext.Session.GetString("Cart");
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<BookViewModel>()
                : JsonConvert.DeserializeObject<List<BookViewModel>>(cartJson);

            cart.Add(book);
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));

            TempData["Message"] = "Kitap sepete eklendi!";
            return RedirectToAction("Index", "Books");
        }

        public IActionResult Checkout()
        {
            var cartJson = HttpContext.Session.GetString("Cart");

            Console.WriteLine("Checkout'ta alınan Cart JSON: " + cartJson); //test

            if (string.IsNullOrEmpty(cartJson))
            {
                TempData["Error"] = "Sepetiniz boş!";
                return RedirectToAction("Index", "Books");
            }

            var cart = JsonConvert.DeserializeObject<List<BookViewModel>>(cartJson);

            if (cart == null || cart.Count == 0)
            {
                TempData["Error"] = "Sepetiniz boş!";
                return RedirectToAction("Index", "Books");
            }

            ViewBag.TotalPrice = cart.Sum(x => x.Price).ToString("0.00");

            return View(cart); 
        }

        [HttpPost]
        public async Task<IActionResult> CheckoutConfirm()
        {
            Console.WriteLine("CheckoutConfirm başladı");

            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
            {
                TempData["Error"] = "Sepetiniz boş!";
                Console.WriteLine("Sepet boş");
                return RedirectToAction("Index", "Books");
            }

            var cart = JsonConvert.DeserializeObject<List<BookViewModel>>(cartJson);

            if (cart == null || cart.Count == 0)
            {
                TempData["Error"] = "Sepetiniz boş!";
                return RedirectToAction("Index", "Books");
            }

            var client = _httpClientFactory.CreateClient("BookAPI");

            var order = new
            {
                UserId = 1, 
                OrderDate = DateTime.Now,
                TotalPrice = cart.Sum(x => x.Price),
                OrderItems = cart.Select(b => new
                {
                    BookId = b.Id,
                    Quantity = 1
                })
            };

            var json = JsonConvert.SerializeObject(order);
            Console.WriteLine("Gönderilen sipariş JSON: " + json);

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/api/orders", content);

            if (response.IsSuccessStatusCode)
            {
                HttpContext.Session.Remove("Cart");
                TempData["Message"] = "Siparişiniz başarıyla alındı!";
                return RedirectToAction("Index", "Books");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            TempData["Error"] = "Sipariş sırasında bir hata oluştu: " + errorContent;
            return RedirectToAction("Checkout");
        }
    }
}