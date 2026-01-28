using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;
using OnlineShop.Data;
using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore.Query.Internal;



namespace OnlineShop.services
{
    public class OrderService
    {
        private readonly ApplicationDbContext _db;
        public OrderService(ApplicationDbContext db)
        {
            _db = db;
        }

        //create
        public Order CreateOrder(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(Order));

            order.OrderDate = DateTime.Now;
            order.Status = OrderStatus.Pending;

            _db.Orders.Add(order);
            _db.SaveChanges();
            return order;
        }

 

        //read
        public List<Order> GetAllOrders()
        {
            return _db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .ToList();


        }
        //read by id
        public Order? GetOrderById(int id)
        {
            return _db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .FirstOrDefault(o => o.Id == id);
        }

        //update
        public void UpdateOrder(Order updated)
        {
            if (updated == null) throw new ArgumentNullException(nameof(Order));
            var existingOrder = _db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == updated.Id);
            if (existingOrder == null) { throw new Exception("Order not found"); }

            existingOrder.ShippingAddress = updated.ShippingAddress;
            existingOrder.RecipientName = updated.RecipientName;
            existingOrder.RecipientPhone = updated.RecipientPhone;
            existingOrder.Status = updated.Status;
            existingOrder.OrderItems.Clear();
            foreach (var item in updated.OrderItems)
            {
                existingOrder.OrderItems.Add(item);
            }
            _db.SaveChanges();



        }
        public void UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var order = _db.Orders.Find(orderId);
            if (order != null)
            {
                order.Status = status;
                _db.SaveChanges();
            }
        }
        //delete
        public void DeleteOrder(int orderId)
        {
            var Order = _db.Orders
                .Include (o => o.OrderItems)
                .FirstOrDefault(o => o.Id == orderId);
            if (Order != null)
            {
                _db.OrderItems.RemoveRange(Order.OrderItems);
                _db.Orders.Remove(Order);
                _db.SaveChanges();
            }
        }

    }
       
}
