using AuroraJoaillerieWeb.Data;
using AuroraJoaillerieWeb.Entities;
using AuroraJoaillerieWeb.Repositories.Abstract;
using Microsoft.AspNetCore.Mvc.DataAnnotations;

namespace AuroraJoaillerieWeb.Repositories.Concrete
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public IQueryable Orders => _context.Orders;
        public void SaveOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }
    }
}
