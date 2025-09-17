using System.ComponentModel.DataAnnotations;

namespace EcommAPP.Areas.Admin.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; }

        
        public string Description { get; set; }

        public string? Image { get; set; }
        public double Price { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int? CategoryId { get; set; }   // Foreign Key
        public Category? Category { get; set; }  // Navigation Property


    }
}
