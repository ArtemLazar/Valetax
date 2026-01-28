using System.Text;
using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Domain.Entities;
using FxNet.Test.Domain.Exceptions;

namespace FxNet.Test.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext, IJournalRepository journalRepository)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception exception)
        {
            var eventId = GetOrCreateEventId(httpContext);
            var parameters = await GetRequestParametersAsync(httpContext);
            var journal = new JournalEvent
            {
                EventId = eventId,
                CreatedAt = DateTime.UtcNow,
                Parameters = parameters,
                Text = BuildText(exception)
            };

            await journalRepository.CreateAsync(journal, httpContext.RequestAborted);

            httpContext.Response.Clear();
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/json";

            if (exception is SecureException secureException)
            {
                await httpContext.Response.WriteAsJsonAsync(new
                {
                    type = "Secure",
                    id = eventId,
                    data = new
                    {
                        message = secureException.Message
                    }
                });
            }
            else
            {
                await httpContext.Response.WriteAsJsonAsync(new
                    {
                        type = "Exception",
                        id = eventId,
                        data = new
                        {
                            message = $"Internal server error ID = {eventId}"
                        }
                    }
                );
            }
        }
    }

    private static async Task<string> GetRequestParametersAsync(HttpContext httpContext)
    {
        var sb = new StringBuilder();

        if (httpContext.Request.Query.Count != 0)
        {
            sb.AppendLine("Query: ");

            foreach (var query in httpContext.Request.Query)
            {
                sb.AppendLine($"{query.Key}: {query.Value}");
            }
        }

        if (httpContext.Request.ContentLength <= 0)
        {
            return sb.ToString();
        }

        httpContext.Request.EnableBuffering();
        httpContext.Request.Body.Position = 0;

        using var reader = new StreamReader(
            httpContext.Request.Body,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            leaveOpen: true
        );

        var body = await reader.ReadToEndAsync();

        httpContext.Request.Body.Position = 0;

        sb.AppendLine("Body: ");
        sb.AppendLine(body);

        return sb.ToString();
    }

    private static string BuildText(Exception exception)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"Exception: {exception.GetType().Name}");
        sb.AppendLine($"Message: {exception.Message}");
        sb.AppendLine($"Timestamp: {DateTime.UtcNow:O}");
        sb.AppendLine();
        sb.AppendLine(exception.ToString());

        return sb.ToString();
    }

    private static long GetOrCreateEventId(HttpContext context)
    {
        const string key = "EventId";

        if (context.Items.TryGetValue(key, out var value) && value is long id)
        {
            return id;
        }

        var eventId = DateTime.UtcNow.Ticks;

        context.Items[key] = eventId;

        return eventId;
    }
}