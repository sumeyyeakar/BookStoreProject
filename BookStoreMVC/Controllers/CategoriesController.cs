using BookStoreMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;

namespace BookStoreMVC.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoriesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync("/api/categories");

            if (!response.IsSuccessStatusCode)
                return View(new List<CategoryViewModel>());

            var categories = await response.Content.ReadFromJsonAsync<List<CategoryViewModel>>();

            ViewBag.KategoriSayisi = categories.Count;

            return View(categories);
        }
        public async Task<IActionResult> BooksByCategory(int id)
        {
            var client = _httpClientFactory.CreateClient("BookAPI");
            var response = await client.GetAsync($"/api/books/bycategory/{id}");

            if (!response.IsSuccessStatusCode)
                return View("Index", new List<BookViewModel>());

            var books = await response.Content.ReadFromJsonAsync<List<BookViewModel>>();

            //örnek
            TempData["KategoriBilgisi"] = $"Kategori ID: {id}";

            return View("BooksByCategory", books);
        }
    }
}