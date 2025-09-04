using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Camagru42.Utilities
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class MultipartFormDataAttribute : ActionFilterAttribute
    {
        // This attribute can be used to indicate that a controller action expects multipart/form-data requests.
        // It can be extended with additional properties or methods if needed in the future.
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;

            if (request.HasFormContentType &&
                request.ContentType.StartsWith("multipart/form-data", StringComparison.OrdinalIgnoreCase))
                return;
            context.Result = new StatusCodeResult(StatusCodes.Status415UnsupportedMediaType);
        }

    }
}
