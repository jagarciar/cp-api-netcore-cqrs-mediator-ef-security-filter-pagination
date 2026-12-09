using OrderManagement.Application.Exceptions;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ExceptionDomain ex)
            {
                context.Response.StatusCode = 400; // Bad Request
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (ExceptionApplication ex)
            {
                context.Response.StatusCode = 400; // Bad Request
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500; // Internal Server Error
                await context.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
        }
    }
}
