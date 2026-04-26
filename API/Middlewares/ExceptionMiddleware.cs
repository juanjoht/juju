using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System;
using FluentValidation;
using System.Linq;
using Renci.SshNet.Messages;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ha ocurrido un error no controlado.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            int statusCode = (int)HttpStatusCode.OK;
            string mensaje;
            object errores = null;
            switch (exception)
            {
                case ValidationException vEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    mensaje = "Errores de validación";
                    errores = vEx.Errors.Select(e => new {
                        Campo = e.PropertyName,
                        Mensaje = e.ErrorMessage
                    });
                    break;

                case KeyNotFoundException:
                    statusCode = (int)HttpStatusCode.NotFound;
                    mensaje = "El recurso solicitado no existe.";
                    break;

                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    mensaje = "Error interno en el servidor.";
                    errores = exception.Message;
                    break;
            }

            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsJsonAsync(new
            {
                StatusCode = statusCode,
                Mensaje = mensaje,
                Errores = errores
            });
        }
    }
}
