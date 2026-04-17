using Microsoft.AspNetCore.Diagnostics;
using SmartCart.Application.Common.Exceptions;
using System.Net;
using System.Text.Json;

namespace SmartCartSystem.Extensions;

public static class ExceptionHandlingExtensions
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(appError =>
        {
            appError.Run(async context =>
            {
                context.Response.ContentType = "application/json";

                var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                if (contextFeature != null)
                {
                    var exception = contextFeature.Error;
                    var response = new ErrorResponse();

                    switch (exception)
                    {
                        case AppValidationException validationEx:
                            context.Response.StatusCode = StatusCodes.Status400BadRequest;
                            response = new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status400BadRequest,
                                Message = validationEx.Message,
                                Code = validationEx.Code,
                                Errors = validationEx.Errors
                            };
                            break;

                        case NotFoundException notFoundEx:
                            context.Response.StatusCode = StatusCodes.Status404NotFound;
                            response = new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status404NotFound,
                                Message = notFoundEx.Message,
                                Code = notFoundEx.Code
                            };
                            break;

                        case BusinessException businessEx:
                            context.Response.StatusCode = StatusCodes.Status400BadRequest;
                            response = new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status400BadRequest,
                                Message = businessEx.Message,
                                Code = businessEx.Code
                            };
                            break;

                        default:
                            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                            response = new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status500InternalServerError,
                                Message = "An unexpected error occurred. Please try again later.",
                                Code = "INTERNAL_SERVER_ERROR"
                            };
                            break;
                    }

                    await context.Response.WriteAsJsonAsync(response);
                }
            });
        });

        return app;
    }
}

public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public string? Code { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
