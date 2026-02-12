using System.Diagnostics;

namespace TaskManagementSystem.API.Middlewares
{
    public class GlobalLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalLoggingMiddleware> _logger;

        public GlobalLoggingMiddleware(RequestDelegate next,
            ILogger<GlobalLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var start = Stopwatch.GetTimestamp();

            var requestBody = await ReadRequestBodyAsync(context);

            LogRequest(context, requestBody);

            var originalBody = context.Response.Body;
            await using var responseBuffer = new MemoryStream();
            context.Response.Body = responseBuffer;

            try
            {
                await _next(context);
            }
            finally
            {
                var responseBody = await ReadResponseBodyAsync(context, responseBuffer, originalBody);
                LogResponse(context, start, responseBody);
            }
        }

        private static async Task<string?> ReadRequestBodyAsync(HttpContext context)
        {
            if (context.Request.ContentLength is null or 0)
                return null;

            context.Request.EnableBuffering();

            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            return body;
        }

        private static async Task<string> ReadResponseBodyAsync(HttpContext context, MemoryStream responseBuffer, Stream originalBody)
        {
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            await responseBuffer.CopyToAsync(originalBody);
            context.Response.Body = originalBody;

            return body;
        }

        private void LogRequest(HttpContext context, string? requestBody)
        {
            _logger.LogInformation(
                "Request started {Method} {Path} | Query={Query} {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString.Value,
                requestBody is null ? "" : $"| Body={requestBody}"
            );
        }

        private void LogResponse(HttpContext context, long start, string responseBody)
        {
            var durationMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

            _logger.LogInformation(
                "Request completed {Method} {Path} | Status={StatusCode} | Duration={Duration}ms {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                durationMs,
                string.IsNullOrWhiteSpace(responseBody) ? "" : $"| Body={responseBody}"
            );
        }
    }
}
