using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace MiddlewareServices
{
    public class ExecptionHandlingMiddlewear
    {
        private  readonly RequestDelegate _next;
        private  readonly ILogger<ExecptionHandlingMiddlewear> _logger;
        public ExecptionHandlingMiddlewear(RequestDelegate requestDelegate, ILogger<ExecptionHandlingMiddlewear> logger) {
            _next= requestDelegate;
            _logger = logger;
        }
        public async Task InvokeAsynch( HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex) {
                _logger.LogError(ex,"error");
                await HandleException(httpContext,ex);
            }
            
        }

        private async Task HandleException(HttpContext httpContext, Exception ex)
        {
            throw new NotImplementedException();
        }
    }
}
