

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShop.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }  

        public string? UserId { get; set; }

        public int Quantity { get; set; } 

        public decimal Price { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }

    }

}