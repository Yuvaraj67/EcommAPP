using EcommAPP.Areas.Admin.Models;
using NSubstitute.ReceivedExtensions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommAPP.Areas.Customer.Models
{
    public class Cart

    {
        [Key]
        public int Id { get; set; }

      

       

        
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }
        
        public int Quantity { get; set; }

        public double totalAmount => Product != null ? Product.Price * Quantity : 0;

    }
}
