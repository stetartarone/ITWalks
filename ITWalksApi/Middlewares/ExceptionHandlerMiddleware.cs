using System.Net;

namespace ITWalksApi.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> logger;
        private readonly RequestDelegate next;
        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger, RequestDelegate next )
        {
            this.logger = logger;
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch(Exception ex)
            {
                var erroreId = Guid.NewGuid();
                // Log this exception
                logger.LogError(ex, $"{erroreId} : {ex.Message}");
                //Ritrono un messaggio di errore
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                var error = new
                {
                    Id = erroreId,
                    ErrorMessage = "Stiamo cercando di risolvere il problema. Riprova più tardi"
                };
                await httpContext.Response.WriteAsJsonAsync(error);

            }
        }
    }
}
