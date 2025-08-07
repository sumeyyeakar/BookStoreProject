using BookStoreMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using Newtonsoft.Json;
using BookStoreMVC.Models;

namespace BookStoreMVC.Controllers
{
    public class BooksController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BooksController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Kitap Listesi
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync("/api/books");

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("API çağrısı başarısız!");
                return View(new List<BookViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine("API'den gelen JSON: " + json); 

            var books = JsonConvert.DeserializeObject<List<BookViewModel>>(json); 

            return View(books);
        }
        // Kitap Ekleme Sayfası (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync("/api/categories");

            if (!response.IsSuccessStatusCode)
                return View(new BookViewModel());

            var categoryList = await response.Content.ReadFromJsonAsync<List<CategoryViewModel>>();

            var model = new BookViewModel
            {
                Categories = categoryList
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Create(BookViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                   
                    var extension = Path.GetExtension(model.ImageFile.FileName);

                   
                    var fileName = Guid.NewGuid().ToString() + extension;

                   
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }

                    
                    model.ImageUrl = "/uploads/" + fileName;
                }

                
                var client = _httpClientFactory.CreateClient("BookAPI");
                var book = new
                {
                    title = model.Title,
                    author = model.Author,
                    price = model.Price,
                    categoryId = model.CategoryId,
                    imageUrl = model.ImageUrl 
                };

                var response = await client.PostAsJsonAsync("/api/books", book);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Kitap başarıyla eklendi.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Ekleme sırasında bir hata oluştu.";
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddToFavorites(int bookId)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");

            var favorite = new
            {
                BookId = bookId,
                UserId = 1 
            };

            var json = JsonConvert.SerializeObject(favorite);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/favorites", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Kitap favorilere eklendi!";
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            TempData["Error"] = "Favorilere eklenirken hata oluştu: " + error;
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> ByCategory(int categoryId)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync($"/api/books/bycategory/{categoryId}");

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Kategoriye göre API çağrısı başarısız!");
                return View("Index", new List<BookViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var books = JsonConvert.DeserializeObject<List<BookViewModel>>(json);

            return View("Index", books); 
        }
        // Kitap Detay Sayfası (GET)
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync($"/api/books/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kitap bulunamadı!";
                return RedirectToAction("Index");
            }

            var json = await response.Content.ReadAsStringAsync();
            var book = JsonConvert.DeserializeObject<BookViewModel>(json);

            ViewBag.BookTitle = book.Title;
            ViewData["CategoryName"] = book.CategoryName;

            return View(book);
        }
        public async Task<IActionResult> Favorites()
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync("/api/favorites");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Favoriler yüklenemedi.";
                return RedirectToAction("Index");
            }

            var json = await response.Content.ReadAsStringAsync();
            var favorites = JsonConvert.DeserializeObject<List<FavoriteViewModel>>(json);

            return View(favorites);
        }
        public async Task<IActionResult> RemoveFromFavorites(int id)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.DeleteAsync($"/api/favorites/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Favorilerden kaldırıldı.";
                return RedirectToAction("Favorites");
            }

            TempData["Error"] = "Favoriden kaldırırken bir hata oluştu.";
            return RedirectToAction("Favorites");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");

            // Kitabı getir
            var response = await client.GetAsync($"/api/books/{id}");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var bookJson = await response.Content.ReadAsStringAsync();
            var book = JsonConvert.DeserializeObject<BookViewModel>(bookJson);

            
            var categoryResponse = await client.GetAsync("/api/categories");
            if (categoryResponse.IsSuccessStatusCode)
            {
                var categoryList = await categoryResponse.Content.ReadFromJsonAsync<List<CategoryViewModel>>();
                book.Categories = categoryList;
            }
            else
            {
                book.Categories = new List<CategoryViewModel>(); 
            }

            return View(book);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Model hatalı!";
                return View(model);
            }

            // Görsel varsa işle
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var extension = Path.GetExtension(model.ImageFile.FileName);
                var fileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                model.ImageUrl = "/uploads/" + fileName;
            }

            var client = _httpClientFactory.CreateClient("BookAPI");

            var updatedBook = new
            {
                id = model.Id,
                title = model.Title,
                author = model.Author,
                price = model.Price,
                categoryId = model.CategoryId,
                imageUrl = model.ImageUrl
            };

            var jsonContent = new StringContent(JsonConvert.SerializeObject(updatedBook), Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"/api/books/{model.Id}", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Güncelleme başarılı.";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Güncelleme başarısız oldu.";
            return View(model);
        }
    }
}