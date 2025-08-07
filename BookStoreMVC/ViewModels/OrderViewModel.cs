namespace BookStoreMVC.ViewModels
{
    public class OrderViewModel
    {
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public List<OrderItemViewModel> OrderItems { get; set; }
    }
}