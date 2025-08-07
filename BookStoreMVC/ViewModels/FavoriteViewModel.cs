namespace BookStoreMVC.ViewModels
{
    public class FavoriteViewModel
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int? UserId { get; set; }
        public string BookTitle { get; set; }
    }
}