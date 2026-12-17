using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace VatanAI.Shared.Common.VatanAIApplication.Mvc;

//public class ExceptionMiddleware
//{
//    private readonly RequestDelegate _next;
//    private readonly ILogger<ExceptionMiddleware> _logger;

//    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
//    {
//        _next = next;
//        _logger = logger;
//    }

//    public async Task InvokeAsync(HttpContext context)
//    {
//        try
//        {
//            await _next(context);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex,
//                "Unhandled Exception.خطا Path: {Path}",
//                context.Request.Path);

//            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//            context.Response.ContentType = "application/json";
//        }
//    }
//}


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
        // Read request body as string
        string requestBody = await ReadRequestBody(context.Request);

        // Store original response stream
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            // Read response body as string
            string responseBodyContent = await ReadResponseBody(responseBody);

            // Log as JSON
            var logEntry = new
            {
                timestamp = DateTime.UtcNow,
                request = new
                {
                    method = context.Request.Method,
                    path = context.Request.Path.ToString(),
                    query = context.Request.QueryString.ToString(),
                    body = requestBody
                },
                response = new
                {
                    statusCode = context.Response.StatusCode,
                    body = responseBodyContent
                }
            };

            var json = JsonSerializer.Serialize(logEntry, new JsonSerializerOptions { WriteIndented = true });
            _logger.LogInformation(json);

            // Copy response back
            await responseBody.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    private async Task<string> ReadRequestBody(HttpRequest request)
    {
        if (request.ContentLength == 0)
            return null;

        request.EnableBuffering();
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return body;
    }

    private async Task<string> ReadResponseBody(MemoryStream responseStream)
    {
        if (responseStream.Length == 0)
            return null;

        responseStream.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(responseStream).ReadToEndAsync();
        responseStream.Seek(0, SeekOrigin.Begin);
        return body;
    }
}


public static class ExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseAppExceptionMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionMiddleware>();
    }
}
