using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace OnlineShop.Models
{
    
    public class OrderItem
    {



        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        [Range(0, 999999999)]
        public decimal UnitPrice { get; set; }

        [NotMapped]
        public decimal TotalPrice => Quantity * UnitPrice;

        public OrderItem(Order existingOrder)
        {

        }
        public OrderItem(int productId,  int quantity, decimal unitPrice)
        {
            if (Quantity <= 0) throw new ArgumentOutOfRangeException(nameof(Quantity));
            if (UnitPrice <= 0) throw new ArgumentOutOfRangeException(nameof(UnitPrice));
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;


        }
        public void UpdateQuantity(int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater Than zero");
            Quantity = quantity;
        }

        public void UpdateUnitPrice(decimal unitPrice)
        {
            if (UnitPrice < 0) throw new ArgumentException("Price can not be negative");
            UnitPrice = unitPrice;
        }
        
    }
}
