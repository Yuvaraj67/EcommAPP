namespace EcommAPP.Areas.Admin.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Displaynum { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
