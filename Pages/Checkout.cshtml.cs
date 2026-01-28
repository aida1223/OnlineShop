using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using OnlineShop.Models;
using OnlineShop.services;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;

namespace OnlineShop.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly OrderService _orderService;
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _env;
        public CheckoutModel(OrderService orderService, IWebHostEnvironment env)
        {
            _orderService = orderService;
            _env = env;
        }
        [BindProperty]
        public Order order { get; set; } = new Order();
        [BindProperty]
        public IFormFile? PaymentSlip { get; set; }
        public List<CartItem> cartItem { get; set; }

        public void OnGet()
        {
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            var cartItem = string.IsNullOrEmpty(cartJson)
                    ? new List<CartItem>()
                    : JsonSerializer.Deserialize<List<CartItem>>(cartJson);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            {
                var cartJson = HttpContext.Session.GetString("ShoppingCart");
                List<CartItem> cartItem;
                try
                {
                    cartItem = string.IsNullOrEmpty(cartJson)
                        ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();

                }
                catch
                {
                    cartItem = new List<CartItem>();
                }

            }
            if (cartItem.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Cart is empty");
                return Page();
            }
            foreach (var item in cartItem)
            {
                order.AddItem(item.ProductId, item.Quantity, item.Price);
            }
            if (PaymentSlip != null && PaymentSlip.Length>0)
            {
                if (PaymentSlip.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("PaymentSlip", "file size shouldent be greater than 5MB");
                    return Page();
                }
                var allowedExtension = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                var extension = Path.GetExtension(PaymentSlip.FileName).ToLower();
                if (!allowedExtension.Contains(extension))
                {
                    ModelState.AddModelError("PaymentSlip", "the file should only be of type jpg, jpeg, png, pdf");
                    return Page();
                }
                var uploads = Path.Combine(_env.WebRootPath, "uploads", "payment-Slip");
                if(!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);
                var FileName = Guid.NewGuid() + extension;
                var filePath = Path.Combine(uploads, FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await PaymentSlip.CopyToAsync(stream);
                }
                order.TransactionId = FileName;
                
            }
            order.Status = OrderStatus.Pending;
            _orderService.CreateOrder(order);
            HttpContext.Session.Remove("ShoppingCart");
            TempData["success"] = "order placed succssesfully";
            return RedirectToPage("/Index");

        }
    }


}
