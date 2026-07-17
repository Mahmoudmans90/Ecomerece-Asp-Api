using Ecomerece.Application.Contructs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace Ecomerece.Api.Attributes
{
    public class RedisCashAttribute:ActionFilterAttribute
    {
        private readonly int duration;

        public RedisCashAttribute(int duration)
        {
            this.duration = duration;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cachService = context.HttpContext.RequestServices.GetRequiredService<ICachService>();
            var cachKey = getCashKey(context.HttpContext.Request);
            var cached = await cachService.GetAsync(cachKey);
            if (!string.IsNullOrEmpty(cached))
            {
                context.Result = new ContentResult()
                {
                    Content = cached,
                    ContentType = "application/json",
                };
                return;
            }
            var executed  = await next.Invoke();
            if (executed.Result is OkObjectResult { Value : not null} ok)
            {
                await cachService.SetAsync(cachKey, ok.Value, TimeSpan.FromSeconds(duration));
            }
            return;
        }
        private static string getCashKey(HttpRequest request) {
            var key = new StringBuilder();
            key.Append(request.Path).Append("?");
            foreach (var (k , v) in request.Query.OrderBy(q=>q.Key))
            {
                key.Append(k).Append("=").Append(v).Append("&");
            }
            return key.ToString();
        }
    }
}
