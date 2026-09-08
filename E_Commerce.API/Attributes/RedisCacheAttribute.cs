using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSec;

        public RedisCacheAttribute(int durationInSec = 60)
        {
            _durationInSec = durationInSec;
        }
        
            
        
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // get cache service from container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cahceKey = CreateCahceKey(context.HttpContext.Request);
            var data = await cacheService.GetDataAsync(cahceKey);


            // If Data Exists in Cache => Get Data from Cache and Skip Endpoint Execution
            if (!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };

                return;
            }


            // If Data Does Not Exist in Cache => Execute Endpoint and Store Data in Cache
           var excutedContext =  await next.Invoke();
             if(excutedContext.Result is OkObjectResult { Value: not null } ok)
            {
                await cacheService.SetDataAsync(cahceKey, ok.Value , TimeSpan.FromSeconds(_durationInSec));
            }



        }

        private static string CreateCahceKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);

            if (request.Query.Any())
            {
                key.Append("?");
                foreach (var (k , v) in request.Query.OrderBy(x=>x.Key))
                {
                    key.Append(k).Append("=").Append(v).Append('&');
                }
            }
            return key.ToString();
        }
    }
}
