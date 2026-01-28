using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Infrastructure;
using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.services;
using System.Text.Json;

namespace OnlineShop.Pages
{
    public class CartModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _env;

        public CartModel(IProductService productService, IWebHostEnvironment env)
        {
            _productService = productService;
            _env = env;
        }

        public List<CartItem> CartItems { get; set; } = new();

        public void OnGet()
        {
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            CartItems = cartJson == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson)!;


        }
        

        public IActionResult OnPostIncrease(int id)
        {
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            var cart = cartJson == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson)!;
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
            {
                var Stock = _productService.GetStock(item.ProductId);
                if (item.Quantity < Stock)
                {
                    item.Quantity++;
                }
                else
                {
                    TempData["Error"] = "you have reached the maximum available stock";
                }

                    HttpContext.Session.SetString("ShoppingCart", JsonSerializer.Serialize(cart));
                
            }
            return RedirectToPage();
        }

        public IActionResult OnPostDecrease(int id)
        {
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            var cart = cartJson == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson)!;
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity < 1)
                
                    cart.Remove(item);
                
            }
            HttpContext.Session.SetString("ShoppingCart", JsonSerializer.Serialize(cart));

            return RedirectToPage();
        }

        public IActionResult OnPostRemove(int id)
        {
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            var cart = cartJson == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson)!;
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
            {

                cart.Remove(item);

                HttpContext.Session.SetString("ShoppingCart", JsonSerializer.Serialize(cart));
                return RedirectToPage();
            }
            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            HttpContext.Session.Remove("ShoppingCart");
            return RedirectToPage();
        }


        


    }
}