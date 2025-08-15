using BobsCorn.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace BobsCorn.Filters
{
    public class CornBuyLimitFilter : IActionFilter
    {
        private readonly IMemoryCache _cache;
        private readonly ICornOrders _cornOrders;
        private readonly int _maxSuccessfulRequests;
        private readonly TimeSpan _timeWindow;

        public CornBuyLimitFilter(IMemoryCache cache, ICornOrders cornOrders, int maxSuccessfulRequests, TimeSpan timeWindow)
        {
            _cache = cache;
            _cornOrders = cornOrders;
            _maxSuccessfulRequests = maxSuccessfulRequests;
            _timeWindow = timeWindow;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var clientIdentifier = context.HttpContext.Connection.RemoteIpAddress?.ToString();
            var cacheKey = $"CornBuyer{clientIdentifier}";

            if (_cache.TryGetValue(cacheKey, out int successfulRequests) && successfulRequests >= _maxSuccessfulRequests)
            {
                _cornOrders.Add(new Models.Db.CornOrder() { ClientIp = clientIdentifier, Status = Models.Enums.CornORderStatus.Rejected });
                context.Result = new StatusCodeResult(429); 
                return;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception == null && (context.Result is OkResult || context.Result is OkObjectResult))
            {
                var clientIdentifier = context.HttpContext.Connection.RemoteIpAddress?.ToString();
                var cacheKey = $"CornBuyer{clientIdentifier}";

                _cache.Set(cacheKey, _cache.Get<int>(cacheKey) + 1, _timeWindow);
            }
        }
    }

    public class CornBuyLimitFilterAttribute : TypeFilterAttribute
    {
        public CornBuyLimitFilterAttribute(int limit, int seconds) : base(typeof(CornBuyLimitFilter))
        {
            Arguments = new object[] { limit, TimeSpan.FromSeconds(seconds) };
        }
    }
}
