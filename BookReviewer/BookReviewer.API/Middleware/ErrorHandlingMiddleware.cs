using BookReviewer.API.Helpers;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace BookReviewer.API.Middleware;

/// <summary>
/// Tratamento global de exceções. Todas as respostas de erro seguem o formato ErrorResponse:
/// { "statusCode": 404, "message": "...", "errors": { "Campo": ["..."] } }
/// "details" (mensagem técnica) só aparece em Development.
/// </summary>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger, IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            await ApiJson.WriteErrorAsync(context.Response, ex.StatusCode, ex.Message, ex.Errors);
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry })
        {
            await ApiJson.WriteErrorAsync(context.Response, StatusCodes.Status409Conflict, "Este registro já existe.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro não tratado em {Method} {Path}", context.Request.Method, context.Request.Path);
            await ApiJson.WriteErrorAsync(context.Response, StatusCodes.Status500InternalServerError,
                "Ocorreu um erro interno no servidor. Tente novamente mais tarde.",
                details: env.IsDevelopment() ? ex.Message : null);
        }
    }
}
