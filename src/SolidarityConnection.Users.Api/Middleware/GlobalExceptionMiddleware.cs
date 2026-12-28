using SolidarityConnection.Users.Application.Exceptions;
using SolidarityConnection.Users.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace SolidarityConnection.Users.Api.Middleware;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            DomainException domainEx => (StatusCodes.Status400BadRequest, "Erro de validação de domínio", domainEx.Message),
            UnauthorizedException authEx => (StatusCodes.Status401Unauthorized, "Não autorizado", authEx.Message),
            NotFoundException notFoundEx => (StatusCodes.Status404NotFound, "Recurso não encontrado", notFoundEx.Message),
            ConflictException conflictEx => (StatusCodes.Status409Conflict, "Conflito de dados", conflictEx.Message),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno no servidor", "Ocorreu um erro inesperado ao processar a requisição.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Erro inesperado na requisição {Method} {Path}", context.Request.Method, context.Request.Path);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
