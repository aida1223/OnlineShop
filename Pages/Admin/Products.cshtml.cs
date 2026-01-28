using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineShop.Models;
using OnlineShop.services;

namespace OnlineShop.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ProductsModel : PageModel
    {
        private readonly ProductService _productService;
        private readonly IWebHostEnvironment _env;

        public ProductsModel(ProductService productService, IWebHostEnvironment env)
        {
            _productService = productService;
            _env = env;
        }

        public List<Product> Products { get; set; } = new();

        [BindProperty]
        public Product Product { get; set; } = new();

        [BindProperty]
        public IFormFile ProductImage { get; set; }

        public async Task OnGetAsync()
        {
            Products = (await _productService.GetAllAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (!ModelState.IsValid) return Page();
            if (ProductImage != null && ProductImage.Length > 0)
            {
                var upload = Path.Combine(_env.WebRootPath, "uploads", "products");
                if (!Directory.Exists(upload))
                    Directory.CreateDirectory(upload);

                var fileName = Guid.NewGuid() + Path.GetExtension(ProductImage.FileName);
                var filePath = Path.Combine(upload, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await ProductImage.CopyToAsync(stream);

                Product.Image = fileName;
            }

            await _productService.CreateAsync(Product);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            if (!ModelState.IsValid) return Page();
            if (ProductImage != null && ProductImage.Length > 0)
            {
                var upload = Path.Combine(_env.WebRootPath, "uploads", "products");
                if (!Directory.Exists(upload))
                    Directory.CreateDirectory(upload);

                var fileName = Guid.NewGuid() + Path.GetExtension(ProductImage.FileName);
                var filePath = Path.Combine(upload, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await ProductImage.CopyToAsync(stream);

                Product.Image = fileName;
            }

            await _productService.UpdateAsync(Product);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _productService.DeleteAsync(id);
            return RedirectToPage();
        }
    }
}

