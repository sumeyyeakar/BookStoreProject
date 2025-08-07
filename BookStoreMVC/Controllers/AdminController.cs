using Microsoft.AspNetCore.Mvc;
using BookStoreMVC.ViewModels;
using System.Net.Http.Json;
using Newtonsoft.Json;
using System.Text;

namespace BookStoreMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync("/api/books");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kitaplar alınamadı.";
                return View(new List<BookViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var books = JsonConvert.DeserializeObject<List<BookViewModel>>(json);

            return View(books);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.DeleteAsync($"/api/books/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Silme işlemi başarısız!";
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");

            var bookResponse = await client.GetAsync($"/api/books/{id}");
            var categoryResponse = await client.GetAsync("/api/categories");

            if (!bookResponse.IsSuccessStatusCode || !categoryResponse.IsSuccessStatusCode)
            {
                TempData["Error"] = "Kitap bilgisi alınamadı!";
                return RedirectToAction("Index");
            }

            var bookJson = await bookResponse.Content.ReadAsStringAsync();
            var book = JsonConvert.DeserializeObject<BookViewModel>(bookJson);

            var categories = await categoryResponse.Content.ReadFromJsonAsync<List<CategoryViewModel>>();
            book.Categories = categories;

            return View(book);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(BookViewModel model)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");

            // Görsel
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                model.ImageUrl = "/uploads/" + uniqueFileName;
            }

            // API'ye JSON gönder
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"/api/books/{model.Id}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            // Hatalıysa kategorileri tekrar yükle ve formu göster
            var categoryResponse = await client.GetAsync("/api/categories");
            if (categoryResponse.IsSuccessStatusCode)
            {
                var categoryList = await categoryResponse.Content.ReadFromJsonAsync<List<CategoryViewModel>>();
                model.Categories = categoryList ?? new List<CategoryViewModel>();
            }

            TempData["Error"] = "Güncelleme başarısız oldu.";
            return View(model);
        }
    }
}