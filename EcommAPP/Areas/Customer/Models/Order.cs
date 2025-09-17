namespace EcommAPP.Areas.Customer.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalAmount { get; set; }
        public string Status { get; set; }

        public ICollection<Cart> CartItems { get; set; }
    }
}
