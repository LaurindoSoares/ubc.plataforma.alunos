using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Alunos.Plataforma.API.Filters
{
    public class LoggingExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var exception = context.Exception;

            // ======================
            // 400 - Validation Error
            // ======================
            if (exception is ValidationException validationEx)
            {
                context.Result = new BadRequestObjectResult(validationEx.Errors);
                context.ExceptionHandled = true;
                return;
            }

            // ======================
            // 500 - Generic Error
            // ======================
            context.Result = new ObjectResult("Erro interno no servidor")
            {
                StatusCode = 500
            };

            context.ExceptionHandled = true;
        }
    }
}