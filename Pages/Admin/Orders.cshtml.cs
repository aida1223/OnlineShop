using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineShop.Models;
using OnlineShop.services;

namespace OnlineShop.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class OrdersModel : PageModel
    {
        private readonly OrderService _orderService;

        public OrdersModel(OrderService orderService)
        {
            _orderService = orderService;
        }

        public List<Order> Orders { get; set; }

        public void OnGet()
        {
            Orders = _orderService.GetAllOrders();
        }

        public IActionResult OnPostPaid(int id)
        {
            _orderService.UpdateOrderStatus(id, OrderStatus.Paid);
            return RedirectToPage();
        }

        public IActionResult OnPostCancelled(int id)
        {
            _orderService.UpdateOrderStatus(id, OrderStatus.Cancelled);
            return RedirectToPage();
        }
    }
}


