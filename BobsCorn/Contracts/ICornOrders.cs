using BobsCorn.Models.Db;

namespace BobsCorn.Contracts
{
    public interface ICornOrders
    {
        List<CornOrder> GetAll(string clientIp);
        CornOrder Add(CornOrder order);
    }
}
