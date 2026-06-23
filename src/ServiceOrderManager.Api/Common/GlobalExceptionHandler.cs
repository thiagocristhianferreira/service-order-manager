using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ServiceOrderManager.Application.Common.Exceptions;
using ServiceOrderManager.Domain.Exceptions;

namespace ServiceOrderManager.Api.Common;

/// <summary>
/// Traduz as exceções da aplicação/domínio em respostas HTTP padronizadas
/// (ProblemDetails). Centraliza aqui para os controllers ficarem limpos.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            ValidationException validation => BuildValidationProblem(validation),
            NotFoundException => Problem(StatusCodes.Status404NotFound, "Recurso não encontrado", exception.Message),
            ConflictException => Problem(StatusCodes.Status409Conflict, "Conflito", exception.Message),
            UnauthorizedException => Problem(StatusCodes.Status401Unauthorized, "Não autorizado", exception.Message),
            DomainException => Problem(StatusCodes.Status400BadRequest, "Regra de negócio violada", exception.Message),
            _ => null
        };

        if (problem is null)
        {
            // erro não previsto: loga o stack trace e devolve 500 genérico
            _logger.LogError(exception, "Erro não tratado ao processar a requisição.");
            problem = Problem(StatusCodes.Status500InternalServerError, "Erro interno",
                "Ocorreu um erro inesperado ao processar a requisição.");
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    private static ProblemDetails Problem(int status, string title, string detail) => new()
    {
        Status = status,
        Title = title,
        Detail = detail
    };

    private static ProblemDetails BuildValidationProblem(ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Falha de validação"
        };
        return problem;
    }
}
