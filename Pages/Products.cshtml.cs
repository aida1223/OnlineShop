using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineShop.Models;
using OnlineShop.services;
using System.Linq;
using System.Text.Json;

namespace OnlineShop.Pages
{
    public class ProductsModel : PageModel
    {
        private readonly IProductService _productService;

        public ProductsModel(IProductService productService)
        {
            _productService = productService;
        }

        public IEnumerable<Product> Products { get; set; } = new List<Product>();

        public async Task OnGetAsync()
        {

            Products = (await _productService.GetAllAsync()).ToList();


        }

        public async Task<IActionResult> OnPostAddToCartAsync(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null || product.Stock <= 0)
            {
                TempData["Error"] = "محصول ناموجود است";
                return RedirectToPage();
            }

            // سبد خرید رو از Session می‌خونیم
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            var cart = cartJson == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson)!;

            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Image = product.Image,
                    Quantity = 1
                });
            }

            // دوباره تو Session ذخیره می‌کنیم
            HttpContext.Session.SetString("ShoppingCart", JsonSerializer.Serialize(cart));

            TempData["Success"] = $"«{product.Name}» به سبد خرید اضافه شد";
            return RedirectToPage();
        }
    }

   

}
