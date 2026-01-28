using OnlineShop.Models;
using static OnlineShop.Pages.IndexModel;

namespace OnlineShop.Data
{
    public static class ProductSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category {Name = "SkinCare"},
                    new Category {Name = "MakeUp"}
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();


            }
            if (!context.Products.Any())
            {

                var firstCategory = context.Categories.First();

                var products = new List<Product>
                {


                        new Product
                        {
                            Name = "moistrizing face cream",
                            Description = "suitable for dry skin",
                            Price = 100000,
                            Stock = 20,
                            Image = "face-cream.jpg",
                            CategoryId = firstCategory.Id,




                        },
                        new Product
                        {
                            Name = "Face Wash",
                            Description = "suitable for dry skin",
                            Price = 200000,
                            Stock = 20,
                            Image = "Face-Wash.jpg",
                            CategoryId = firstCategory.Id,




                        }

                };
                context.Products.AddRange(products);
                context.SaveChanges();
            }
                
                

            
        }
    }
}
