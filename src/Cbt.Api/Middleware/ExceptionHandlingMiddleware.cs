using Cbt.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Cbt.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            logger.LogWarning("Application error {Code}: {Message}", ex.Code, ex.Message);
            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = ex.Code,
                Detail = ex.Message,
                Status = ex.StatusCode,
                Extensions = { ["code"] = ex.Code, ["data"] = ex.Extensions }
            });
        }
    }
}
