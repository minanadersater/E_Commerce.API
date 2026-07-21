using Azure.Core;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSec;

        public RedisCacheAttribute(int DurationInSec)
        {
            _durationInSec = DurationInSec;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            var cached = await cacheService.GetAsync(cacheKey);
            if (!string.IsNullOrEmpty(cached))
            {
                context.Result = new ContentResult()
                {
                    Content = cached,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK

                };
                return;
            }
           
            var Executed = await next.Invoke();
            if(Executed.Result is OkObjectResult okObjectResult)
            {
                var response = okObjectResult.Value;
                if (response != null)
                {
                    await cacheService.SetAsync(cacheKey, response, TimeSpan.FromSeconds(_durationInSec));
                }
            }
            return;


        }
        private static string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();

            key.Append(request.Path).Append("?");

            foreach (var (k, v) in request.Query.OrderBy(x => x.Key))
            {
                key.Append(k).Append("=").Append(v).Append("&");
            }
            return key.ToString();

        }
    }
}