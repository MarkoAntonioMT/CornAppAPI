using BobsCorn.Contracts;
using BobsCorn.Models.Db;

namespace BobsCorn.Services
{
    public class CornOrders : ICornOrders
    {
        private List<CornOrder> orders = [];
        public CornOrders() { }

        public List<CornOrder> GetAll(string clientIp)
        {
            return orders.Where(o => o.ClientIp == clientIp).ToList();
        }

        public CornOrder Add(CornOrder order)
        {
            order.Id = (orders.Count > 0 ? orders.Max(o => o.Id) : 0) + 1;
            order.Quantity = 1;
            order.CreateDate = DateTime.UtcNow;
            orders.Add(order);

            return order;
        }
    }
}
