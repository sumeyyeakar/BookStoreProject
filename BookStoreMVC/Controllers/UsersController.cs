using Microsoft.AspNetCore.Mvc;
using BookStoreMVC.ViewModels;
using System.Net.Http.Json;

public class UsersController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UsersController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var client = _httpClientFactory.CreateClient("BookAPI");
        var response = await client.PostAsJsonAsync("/api/user/login", model);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Email ya da şifre hatalı.");
            return View(model);
        }

        var user = await response.Content.ReadFromJsonAsync<UserViewModel>();

        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("UserRole", user.Role);

        if (user.Role == "Admin")
            return RedirectToAction("Panel", "Admin");
        else
            return RedirectToAction("Index", "Books");
    }
}