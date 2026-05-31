namespace AIPromptManagementSystem.Middleware
{
    /// <summary>
    /// Middleware for logging AI prompt usage specifically when UsePrompt endpoint is called
    /// </summary>
    public class AIUsageMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AIUsageMiddleware> _logger;

        public AIUsageMiddleware(RequestDelegate next, ILogger<AIUsageMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Processes the HTTP request and logs AI usage for /Prompts/UsePrompt endpoint
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            if (context.Request.Path.StartsWithSegments("/Prompts/UsePrompt") && context.Request.Method == "POST")
            {
                _logger.LogInformation(
                    "AI Prompt Used at {Time} via {Method} {Path}",
                    DateTime.UtcNow,
                    context.Request.Method,
                    context.Request.Path
                );
            }
        }
    }
}