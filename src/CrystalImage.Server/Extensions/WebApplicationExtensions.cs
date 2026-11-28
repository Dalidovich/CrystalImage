using CrystalImage.Server.Infrastructure;

namespace CrystalImage.Server.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseCrystalImage(this WebApplication app)
    {
        var page = app.Services.GetRequiredService<EmbeddedIndexPage>();
        app.MapGet("/", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.Headers.CacheControl = "no-store";
            await context.Response.Body.WriteAsync(page.Content, context.RequestAborted);
        });

        var pdfJs = app.Services.GetRequiredService<EmbeddedPdfJs>();
        app.MapGet("/pdfjs/{fileName}", async (string fileName, HttpContext context) =>
        {
            if (!pdfJs.TryGet(fileName, out var content))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            context.Response.ContentType = EmbeddedPdfJs.ContentType;
            context.Response.Headers.CacheControl = "public, max-age=86400";
            await context.Response.Body.WriteAsync(content, context.RequestAborted);
        });
        return app;
    }

    public static async Task<bool> TryStartAsync(this WebApplication app)
    {
        try
        {
            await app.StartAsync();
            return true;
        }
        catch (IOException ex)
        {
            await Console.Error.WriteLineAsync($"Error: cannot start the server. {ex.Message}");
            return false;
        }
    }
}
