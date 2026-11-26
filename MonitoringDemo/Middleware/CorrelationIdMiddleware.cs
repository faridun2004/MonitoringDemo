using Serilog.Context;

namespace MonitoringDemo.Middleware
{
    public class CorrelationIdMiddleware(
      RequestDelegate next)
    {
        private const string HeaderName = "X-Correlation-ID";

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = GetCorrelationId(context);

            context.Response.Headers[HeaderName] = correlationId;

            using (LogContext.PushProperty(
                       "CorrelationId",
                       correlationId))
            {
                await next(context);
            }
        }

        private static string GetCorrelationId(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue(
                    HeaderName,
                    out var headerValue))
            {
                var value = headerValue.ToString();

                if (!string.IsNullOrWhiteSpace(value) && value.Length <= 128)
                {
                    return value;
                }
            }

            return Guid.NewGuid().ToString();
        }
    }
}
