using Library.Entities.ErrorModel;
using Library.Entities.Exceptions;
using Library.Services.Abstracts;
using Microsoft.AspNetCore.Diagnostics;

namespace Library.web.Extensions;

public static class ExceptionMiddlewareExtensions
{
    public static void ConfigureExceptionHandler(this WebApplication app, ILoggerService logger)
    {
        app.UseExceptionHandler(
            appError =>
            {
                appError.Run(async context =>
                {
                    context.Response.ContentType = "application/json";
                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature != null) // null değilse hata var demektir, null ise hata yok demektir
                    {
                        // burada ise revize edildi
                        context.Response.StatusCode = contextFeature.Error switch
                        {
                            NotFoundException => StatusCodes.Status404NotFound,
                            _ => StatusCodes.Status500InternalServerError
                        };
                        logger.Error($"Something went wrong: {contextFeature.Error}"); // hata logluyoruz
                        // Güvenlik için: Beklenmeyen 500 hatalarında sistem detaylarını client'tan gizliyoruz.
                        // Domain hatalarında (Örn: 404) kendi belirlediğimiz mesaj döner.
                        // For security: We hide system details from the client when unexpected 500 errors occur.
                        // For domain errors (e.g., 404), we return our own custom message.
                        var errorMessage = context.Response.StatusCode == StatusCodes.Status500InternalServerError
                            ? "Sunucu kaynaklı beklenmeyen bir hata oluştu."
                            : contextFeature.Error.Message;

                        await context.Response.WriteAsync(new ErrorDetails()
                        {
                            StatusCode = context.Response.StatusCode,
                            Message = errorMessage
                        }.ToString());
                    }
                }
                );
            }
        );
    }
}