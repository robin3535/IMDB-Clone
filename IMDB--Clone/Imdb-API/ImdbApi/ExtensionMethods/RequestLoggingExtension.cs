using ImdbApi.MiddleWares;
using Microsoft.AspNetCore.Builder;

namespace ImdbApi.ExtensionMethods
{
    public static class RequestLoggingExtension
    {
        /// <summary>
        /// Adds the request logging middleware to the application's request pipeline.
        /// </summary>
        /// <param name="app">The application builder used to configure the request pipeline.</param>
        /// <returns>The application builder.</returns>
        public static IApplicationBuilder UseRequestLoggingMiddleWare(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestLoggingMiddleware>();
        }
    }
}