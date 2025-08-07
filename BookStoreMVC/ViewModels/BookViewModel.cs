namespace BookStoreMVC.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? CategoryName { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; } 
        public int CategoryId { get; set; }  
        public List<CategoryViewModel>? Categories { get; set; }  
        public int BookId => Id;
    } 
}