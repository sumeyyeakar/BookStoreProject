using BookStoreAPI.Data;
using BookStoreAPI.Models;
using Microsoft.AspNetCore.Mvc;
using BookStoreAPI.ViewModels;
using Newtonsoft.Json;

namespace BookStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderViewModel orderVM)
        {
            try
            {
                Console.WriteLine("CreateOrder metodu tetiklendi.");

                if (!ModelState.IsValid)
                {
                    Console.WriteLine("ModelState geçersiz.");
                    return BadRequest(ModelState);
                }

                Console.WriteLine("Sipariş oluşturuluyor...");
                var order = new Order
                {
                    UserId = orderVM.UserId,
                    OrderDate = orderVM.OrderDate,
                    TotalPrice = orderVM.TotalPrice,
                    OrderItems = orderVM.OrderItems.Select(oi => new OrderItem
                    {
                        BookId = oi.BookId,
                        Quantity = 1 // Her kitap için sabit 
                    }).ToList()
                };

                Console.WriteLine("Sipariş nesnesi başarıyla oluşturuldu.");
                Console.WriteLine("Order içeriği:");
                Console.WriteLine(JsonConvert.SerializeObject(order));

                _context.Orders.Add(order);
                _context.SaveChanges();

                Console.WriteLine("Sipariş veritabanına kaydedildi.");

                return Ok(order);
            }
            catch (Exception ex)
            {
                Console.WriteLine("HATA OLUŞTU: " + ex.Message);
                return StatusCode(500, "Sunucu hatası: " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var orders = _context.Orders.ToList();
            return Ok(orders);
        }
    }
}