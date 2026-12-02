using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace ImdbApi.Exceptions
{
    public sealed class AppExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;
        private readonly ILogger<AppExceptionHandler> _logger;

        public AppExceptionHandler(
            IProblemDetailsService problemDetailsService,
            ILogger<AppExceptionHandler> logger)
        {
            _problemDetailsService = problemDetailsService;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var appException = exception as AppException;
            var statusCode = appException is null
                ? StatusCodes.Status500InternalServerError
                : (int)appException.StatusCode;

            if (appException is null)
            {
                _logger.LogError(exception, "An unhandled exception occurred.");
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = appException is null
                    ? "Internal Server Error"
                    : ReasonPhrases.GetReasonPhrase(statusCode),
                Detail = appException?.Message ?? "An unexpected error occurred.",
                Instance = httpContext.Request.Path
            };
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;
            await _problemDetailsService.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = problemDetails
            });

            return true;
        }
    }
}
