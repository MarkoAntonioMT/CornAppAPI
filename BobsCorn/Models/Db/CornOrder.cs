using BobsCorn.Models.Enums;
using System.Text.Json.Serialization;

namespace BobsCorn.Models.Db
{
    public class CornOrder
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public CornORderStatus Status { get; set; }
        public string ClientIp { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
