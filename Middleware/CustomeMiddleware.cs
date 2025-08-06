namespace Middleware
{
    public class CustomeMiddleware
    {
        private readonly RequestDelegate _next;
        public CustomeMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)

        {
            Console.WriteLine("before next middleware");
            await _next(context);
            Console.WriteLine("after next middleware");
        }
    }
}
