using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace OnlineShop.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }


        [MaxLength(100)]
        public string Name { get; set; }
        public string? Image { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0,999999999)]
        public decimal Price { get; set; }

        [Range(0,10000)]
        public int Stock { get; set; } 
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? UpdateDate { get; set; }
        

        
    }
}
