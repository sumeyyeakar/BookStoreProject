var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// HTTP Client ayarý
builder.Services.AddHttpClient("BookAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7030/");
});

// SESSION ayarlarý (EN ÖNEMLÝ KISIM)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // Session 60 dakika aktif kalsýn
    options.Cookie.HttpOnly = true; // Client-side script eriþemesin
    options.Cookie.IsEssential = true; // GDPR için gerekli
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// SESSION mutlaka UseRouting ile UseAuthorization arasýnda olmalý
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();