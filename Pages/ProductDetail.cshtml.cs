using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineShop.Models;
using OnlineShop.services;

namespace OnlineShop.Pages
{
    public class ProductDetailsModel : PageModel
    {
        private readonly IProductService _productService;

        public ProductDetailsModel(IProductService productService)
        {
            _productService = productService;
            
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public Product? Product { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Product = await _productService.GetByIdAsync(Id);

            if (Product == null)
                return NotFound();

            return Page();
        }


    }
}
