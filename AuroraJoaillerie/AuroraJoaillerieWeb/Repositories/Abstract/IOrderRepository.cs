using AuroraJoaillerieWeb.Entities;

namespace AuroraJoaillerieWeb.Repositories.Abstract
{
    public interface IOrderRepository
    {
        IQueryable Orders { get; }
        void SaveOrder(Order order);
    }
}
