using BobsCorn.Contracts;
using BobsCorn.Filters;
using BobsCorn.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BobsCorn.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CornOrdersController : ControllerBase
    {
        private readonly ICornOrders _cornOrders;
        private static int CORN_BUY_LIMIT = 1;
        public CornOrdersController(ICornOrders cornOrders) { 
            _cornOrders = cornOrders;
        }

        [HttpPost(Name = "AddOrder")]
        [CornBuyLimitFilter(1, 20)]
        public IActionResult AddOrder([FromBody]CornOrder order)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            if(ip == null)  
                return NotFound();

            if(order.Quantity == 0 || order.Quantity > CORN_BUY_LIMIT)
                return BadRequest();

            return Ok(_cornOrders.Add(new Models.Db.CornOrder() { ClientIp = ip, Status = Models.Enums.CornORderStatus.Success}));
        }
    }
}
