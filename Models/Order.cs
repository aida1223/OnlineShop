using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace OnlineShop.Models
{
    public enum OrderStatus
    {
        
        Pending,
        Cancelled,
        Processing,
        Delivered,
        Paid,
        Shipped,

    }

    public class Order
    {

        
        public int Id { get; set; }
        public string UserId { get; set; } 
        public IdentityUser User { get; set; } 
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; }
        public string OrderNumber { get; private set; }
        public List<OrderItem> OrderItems { get; set; } = [];

        
        [Range(0,double.MaxValue)]
        [MaxLength(800)]
        public string ShippingAddress { get; set; } 
        
        [MaxLength(100)]
        public string RecipientPhone { get; set; } 

        
        [MaxLength(100)]
        public  string RecipientName { get; set; }
        
        [MaxLength(100)]
        public string PaymentRecipientImage { get; set; } 
        public string? PaymentSlipFileName { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? TransactionId { get; set; }
    

        [NotMapped]
        public int ItemCount => OrderItems?.Sum(item => item.Quantity) ?? 0;
        [NotMapped]
        public decimal TotalAmount => OrderItems?.Sum(item => item.Quantity * item.UnitPrice) ?? 0m;

        //constructor generate OrderNumber

        public Order()
        {
            OrderNumber = $"ORD-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        //method 
        public void AddItem(int productId, int quantity, decimal unitPrice)
        {
            OrderItems.Add(new OrderItem(productId, quantity, unitPrice));
        }


    }
}
