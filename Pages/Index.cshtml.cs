using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineShop.Models;
using OnlineShop.services;
using System.Collections.Generic;
using System.Diagnostics;

namespace OnlineShop.Pages
{
    public class IndexModel : PageModel
        
    {
        private readonly IProductService _productService;
        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }
        public required List<Product> Products { get; set; }
        public async Task OneGetAsync()
        {
            Products = (await _productService.GetAllAsync()).ToList();
        }
    
           

           




        }
    }


