using System.Net;
using System.Text.Json;
using CustomerRequestManagement.Domain.Exceptions;

namespace CustomerRequestManagement.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;


        public ExceptionHandlingMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }


        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DomainException ex)
            {
                await HandleException(
                    context,
                    ex.Message,
                    HttpStatusCode.BadRequest);
            }
            catch (ArgumentException ex)
            {
                await HandleException(
                    context,
                    ex.Message,
                    HttpStatusCode.BadRequest);
            }
            catch (Exception)
            {
                await HandleException(
                    context,
                    "Internal server error.",
                    HttpStatusCode.InternalServerError);
            }
        }


        private static async Task HandleException(
            HttpContext context,
            string message,
            HttpStatusCode statusCode)
        {
            context.Response.ContentType =
                "application/json";

            context.Response.StatusCode =
                (int)statusCode;


            var response = new
            {
                message,
                statusCode = (int)statusCode
            };


            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}