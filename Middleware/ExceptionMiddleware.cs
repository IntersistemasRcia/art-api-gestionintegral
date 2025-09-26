using APIArt.core.Exceptions;
using APIArt.Errors;
using Newtonsoft.Json;
using System.Net;

namespace APIArt.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            context.Response.ContentType = "application/json";
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var result = string.Empty;
            string? details;

            switch (ex)
            {
                case NotFoundException notFoundException:
                    statusCode = (int)HttpStatusCode.NotFound;

                    break;

                case RequestValidationException validationException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    details = JsonConvert.SerializeObject(validationException.Errors);
                    result = JsonConvert.SerializeObject(new CodeErrorException(statusCode, ex.Message, details));

                    break;

                case BadRequestException badRequestException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    break;

                case UnauthorizedException unautthorizedException:
                    statusCode = (int)HttpStatusCode.Unauthorized;
                    break;

                case UnauthorizedAccessException unauthorizedAccessException:
                    statusCode = (int)HttpStatusCode.Unauthorized;

                    break;

                case ForbiddenException forbidden:
                    statusCode = (int)HttpStatusCode.Forbidden;
                    result = JsonConvert.SerializeObject(forbidden.Detail == null
                            ? new CodeErrorResponse(statusCode, ex.Message)
                            : new CodeErrorException(statusCode, ex.Message, JsonConvert.SerializeObject(forbidden.Detail))
                        );
                    break;

                default:
                    break;
            }

            if (string.IsNullOrEmpty(result))
            {
                result = _env.IsDevelopment()
                    ? JsonConvert.SerializeObject(new CodeErrorException(statusCode, ex.Message, ex.StackTrace))
                    : JsonConvert.SerializeObject(new CodeErrorResponse(statusCode, ex.Message));
            }

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsync(result);
        }
    }
}

